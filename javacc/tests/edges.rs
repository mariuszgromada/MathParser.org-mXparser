mod parser;
use parser::{Error, Input, Validator};

fn main() {
    // Keep the stack requirement independent of the host process's default.
    std::thread::Builder::new()
        .stack_size(1024 * 1024)
        .spawn(check)
        .unwrap()
        .join()
        .unwrap();
}

fn check() {
    let mut parser = Validator::default();
    assert_eq!(parser::TOKEN_IMAGE.len(), 133);
    assert_eq!(parser::TOKEN_IMAGE[0], "<EOF>");
    assert_eq!(parser::TOKEN_IMAGE[48], "<DECIMAL>");
    assert_eq!(parser::TOKEN_IMAGE[90], "\")\"");
    assert_eq!(parser::TOKEN_IMAGE[130], "\"]\"");
    for text in ["", "1+1", "π+√2"] {
        assert_eq!(parser.validate(Input::Utf8(text)), Ok(()), "{text:?}");
    }
    for (text, start16, end16, encountered, expected) in [
        ("1+", 1, 2, 93, Some(0)),
        ("sin(", 3, 4, 89, Some(0)),
        ("2+3)", 3, 4, 90, Some(0)),
        ("(1", 2, 2, 0, Some(90)),
        ("[x", 2, 2, 0, Some(130)),
        ("1++2", 0, 1, 48, None),
        ("𝑥", 0, 1, 132, None),
    ] {
        assert_eq!(
            parser.validate(Input::Utf8(text)),
            Err(Error::Syntax {
                start16,
                end16,
                encountered,
                expected
            }),
            "{text:?}",
        );
    }
    for unit in [0xD835, 0xDC65] {
        assert_eq!(
            parser.validate(Input::Utf16(&[unit])),
            Err(Error::Syntax {
                start16: 0,
                end16: 1,
                encountered: 132,
                expected: None,
            })
        );
    }
    // The longer prefixes exercise a deeper call path at the same nesting level.
    for prefix in ["(", "f(", "1+2√a√f(1,", "1+2(1)√2√a√f(1,"] {
        for (n, expected) in [(256, Ok(())), (600, Err(Error::DepthLimit))] {
            let text = format!("{}x{}", prefix.repeat(n), ")".repeat(n));
            let units: Vec<_> = text.encode_utf16().collect();
            assert_eq!(
                parser.validate(Input::Utf8(&text)),
                expected,
                "{prefix} at {n}"
            );
            assert_eq!(
                parser.validate(Input::Utf16(&units)),
                expected,
                "{prefix} at {n}"
            );
            assert_eq!(parser.validate(Input::Utf8("1+1")), Ok(()));
        }
    }
}
