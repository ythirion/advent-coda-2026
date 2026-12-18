mod tests;

fn main() {}

use once_cell::sync::Lazy;
use std::collections::HashMap;

const WORD_SEPARATOR: &'static str = "//";
const LETTER_SEPARATOR: char = '/';

pub static MORSE_MAP: Lazy<HashMap<&'static str, &'static str>> = Lazy::new(|| {
    [
        ("*~", "A"), ("~***", "B"), ("~*~*", "C"), ("~**", "D"),
        ("*", "E"), ("**~*", "F"), ("~~*", "G"), ("****", "H"),
        ("**", "I"), ("*~~~", "J"), ("~*~", "K"), ("*~**", "L"),
        ("~~", "M"), ("~*", "N"), ("~~~", "O"), ("*~~*", "P"),
        ("~~*~", "Q"), ("*~*", "R"), ("***", "S"), ("~", "T"),
        ("**~", "U"), ("***~", "V"), ("*~~", "W"), ("~**~", "X"),
        ("~*~~", "Y"), ("~~**", "Z"),
    ].iter().cloned().collect()
});

pub fn decode(message: String) -> Result<String, String> {
    if message.trim().is_empty() {
        return Err("Merci de fournir un message...".to_string());
    }

    let decoded_lines: Result<Vec<String>, String> = message
        .lines()
        .map(|line| decode_words(line.to_string()))
        .collect();

    decoded_lines.map(|lines| lines.join("\n"))
}

fn decode_words(message: String) -> Result<String, String> {
    let words: Result<Vec<String>, String> = message
        .split(WORD_SEPARATOR)
        .map(|word| decode_word(word))
        .collect();

    Ok(words?.join(" "))
}

fn decode_word(word: &str) -> Result<String, String> {
    word.split(LETTER_SEPARATOR)
        .filter(|c| !c.trim().is_empty())
        .map(|c| {
            MORSE_MAP
                .get(c)
                .map(|&letter| letter.to_string())
                .ok_or_else(|| format!("inconnu : {}", c))
        })
        .collect()
}