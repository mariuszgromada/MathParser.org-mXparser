// Compile with -O next to each parser.rs under comparison.
mod parser;
use parser::{Input, Validator};
use std::hint::black_box;
use std::time::Instant;

fn measure(title: &str, count: usize, mut check: impl FnMut(usize) -> bool) {
    for n in 0..count / 4 {
        black_box(check(n));
    }
    let mut rounds = [0u128; 7];
    let mut accepted = 0;
    for elapsed in &mut rounds {
        let now = Instant::now();
        for n in 0..count {
            accepted += usize::from(black_box(check(n)));
        }
        *elapsed = now.elapsed().as_nanos();
    }
    rounds.sort_unstable();
    let ns = |round: usize| rounds[round] as f64 / count as f64;
    println!(
        "{title}: {:.1} ns/validation [{:.1}, {:.1}], {accepted} accepted",
        ns(3),
        ns(0),
        ns(6)
    );
}

fn main() {
    let cases = [
        "1+1", "sin(x)", "π+√2", "f(2*x,3)", "x+", "2+3)", "1++2", "sin(",
    ];
    let units = cases.map(|s| s.encode_utf16().collect::<Vec<_>>());
    let mut v = Validator::default();
    measure("fresh UTF-8", 80_000, |i| {
        Validator::default()
            .validate(Input::Utf8(black_box(cases[i % cases.len()])))
            .is_ok()
    });
    measure("reuse UTF-8", 80_000, |i| {
        v.validate(Input::Utf8(black_box(cases[i % cases.len()])))
            .is_ok()
    });
    measure("reuse UTF-16", 80_000, |i| {
        v.validate(Input::Utf16(black_box(&units[i % cases.len()])))
            .is_ok()
    });
    let longer = [
        "1+".repeat(200) + "x",
        "1+".repeat(200),
        "f(".repeat(96) + "x" + &")".repeat(96),
        "1+2√a√f(1,".repeat(96) + "x" + &")".repeat(95),
    ];
    let units = longer.map(|s| s.encode_utf16().collect::<Vec<_>>());
    measure("long UTF-16 reuse", 4_000, |i| {
        v.validate(Input::Utf16(black_box(&units[i % units.len()])))
            .is_ok()
    });
}
