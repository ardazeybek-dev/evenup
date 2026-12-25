namespace Evenup

open System
open System.Globalization
open System.Text

/// Turns the bytes of a ledger into text.
module Decoding =

    let private strictUtf8 = UTF8Encoding(false, true)

    /// Code page for bytes that are not UTF-8: the one the user's language had
    /// before UTF-8 (1254 for Turkish), or Western European when it has none.
    let private legacyCodePage () =
        match CultureInfo.CurrentCulture.TextInfo.ANSICodePage with
        | 0 | 65001 -> 1252
        | page -> page

    /// Reads UTF-8, UTF-16 with a byte order mark, and older single-byte files.
    let decode (bytes: byte[]) : string =
        let startsWith (mark: byte list) =
            bytes.Length >= mark.Length && List.forall2 (=) mark (List.ofArray bytes[.. mark.Length - 1])
        if startsWith [ 0xEFuy; 0xBBuy; 0xBFuy ] then Encoding.UTF8.GetString(bytes, 3, bytes.Length - 3)
        elif startsWith [ 0xFFuy; 0xFEuy ] then Encoding.Unicode.GetString(bytes, 2, bytes.Length - 2)
        elif startsWith [ 0xFEuy; 0xFFuy ] then Encoding.BigEndianUnicode.GetString(bytes, 2, bytes.Length - 2)
        else
            try
                strictUtf8.GetString bytes
            with :? DecoderFallbackException ->
                Encoding.RegisterProvider CodePagesEncodingProvider.Instance
                Encoding.GetEncoding(legacyCodePage ()).GetString bytes
