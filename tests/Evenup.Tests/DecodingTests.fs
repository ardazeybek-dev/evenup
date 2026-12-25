module Evenup.Tests.DecodingTests

open System.Globalization
open System.Text
open Xunit
open Evenup

let private text = "people ayşe ışık çağrı\n"

[<Fact>]
let ``reads UTF-8 with and without a byte order mark`` () =
    Assert.Equal(text, Decoding.decode (Encoding.UTF8.GetBytes text))
    Assert.Equal(text, Decoding.decode (Array.append [| 0xEFuy; 0xBBuy; 0xBFuy |] (Encoding.UTF8.GetBytes text)))

[<Fact>]
let ``reads UTF-16 in both byte orders`` () =
    for encoding in [ Encoding.Unicode; Encoding.BigEndianUnicode ] do
        Assert.Equal(text, Decoding.decode (Array.append (encoding.GetPreamble()) (encoding.GetBytes text)))

[<Fact>]
let ``reads a file saved in the code page of the user's language`` () =
    Encoding.RegisterProvider CodePagesEncodingProvider.Instance
    let before = CultureInfo.CurrentCulture
    try
        CultureInfo.CurrentCulture <- CultureInfo "tr-TR"
        Assert.Equal(text, Decoding.decode (Encoding.GetEncoding(1254).GetBytes text))
    finally
        CultureInfo.CurrentCulture <- before

[<Fact>]
let ``empty input is empty text`` () = Assert.Equal("", Decoding.decode [||])
