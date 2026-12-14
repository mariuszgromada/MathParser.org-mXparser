// Standalone test program only. It sees the private lexer inside this test crate.
include!("parser.rs");
use std::fmt::Write;

fn main() {
    if std::env::args().nth(1).as_deref() == Some("--images") {
        for image in TOKEN_IMAGE {
            println!("{image}");
        }
        return;
    }
    let mut validator = Validator::default();
    let mut scratch = Buffers::default();
    for line in std::io::stdin().lines() {
        let units: Vec<u16> = line
            .unwrap()
            .split_ascii_whitespace()
            .map(|s| s.parse().unwrap())
            .collect();
        let mut lexer = Parser::new(&units, &mut scratch);
        let mut out = String::new();
        loop {
            let t = match lexer.lex() {
                Ok(t) => t,
                Err(Error::Lexical { offset16, unit }) => {
                    write!(out, "LEX,{offset16},{unit};").unwrap();
                    break;
                }
                Err(other) => panic!("technical lexer failure: {other:?}"),
            };
            write!(out, "{},{},{}:", t.kind, t.start, t.end).unwrap();
            for unit in &units[t.start..t.end] {
                write!(out, "{unit}/").unwrap();
            }
            out.push(';');
            if t.kind == 0 {
                break;
            }
        }
        let result = validator.validate(Input::Utf16(&units));
        if let Ok(text) = String::from_utf16(&units) {
            assert_eq!(
                result,
                validator.validate(Input::Utf8(&text)),
                "encoding mismatch for {text:?}"
            );
        }
        match result {
            Ok(()) => out.push_str("OK"),
            Err(Error::Lexical { offset16, unit }) => write!(out, "LEX,{offset16},{unit}").unwrap(),
            Err(Error::Syntax {
                start16,
                end16,
                encountered,
                expected,
            }) => write!(
                out,
                "SYN,{start16},{end16},{encountered},{}",
                expected.map(i64::from).unwrap_or(-1)
            )
            .unwrap(),
            Err(other) => panic!("technical failure: {other:?}"),
        }
        println!("{out}");
    }
}
