module Evenup.Tests.CliTests

open System
open System.IO
open Xunit
open Evenup

/// Runs the command line in this process; returns the exit code and stderr.
let private run (args: string list) =
    let out, err = Console.Out, Console.Error
    use stdout = new StringWriter()
    use stderr = new StringWriter()
    Console.SetOut stdout
    Console.SetError stderr
    try
        let code = Program.main (Array.ofList (args @ [ "--no-color" ]))
        code, stderr.ToString()
    finally
        Console.SetOut out
        Console.SetError err

let private withLedger (test: string -> unit) =
    let path = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString "N" + ".evenup")
    File.WriteAllText(path, "people a b\na paid 10\n")
    try test path finally File.Delete path

[<Fact>]
let ``a valid ledger settles`` () =
    withLedger (fun path -> Assert.Equal(0, fst (run [ "settle"; path; "--exact-limit"; "5" ])))

[<Fact>]
let ``bad numbers are errors, not silently ignored`` () =
    withLedger (fun path ->
        for value in [ "abc"; "-4"; "23" ] do
            let code, err = run [ "settle"; path; "--exact-limit"; value ]
            Assert.Equal(2, code)
            Assert.Contains("--exact-limit", err))
    let code, err = run [ "serve"; "--port"; "99999" ]
    Assert.Equal(2, code)
    Assert.Contains("--port", err)

[<Fact>]
let ``unknown options are named`` () =
    withLedger (fun path ->
        let code, err = run [ "settle"; path; "--gredy" ]
        Assert.Equal(2, code)
        Assert.Contains("--gredy", err))

[<Fact>]
let ``writing over a folder is an error message, not a crash`` () =
    withLedger (fun path ->
        let code, err = run [ "report"; path; "-o"; Path.GetTempPath() ]
        Assert.Equal(2, code)
        Assert.Contains("error:", err))
