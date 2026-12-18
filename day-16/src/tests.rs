#[cfg(test)]
mod morse_tests {
    use crate::decode;
    use std::fs;

    #[test]
    fn fail_for_empty_string() {
        assert_eq!(
            decode("".to_string()),
            Err("Merci de fournir un message...".to_string())
        );
    }

    #[test]
    fn decode_single_word() {
        assert_eq!(
            decode("~*~*/~~~/~**/*~".to_string()),
            Ok("CODA".to_string()));
    }

    #[test]
    fn decode_two_words() {
        let msg = "*~/***/~*//**~/*~*";
        assert_eq!(decode(msg.to_string()), Ok("ASN UR".to_string()));
    }

    #[test]
    fn decode_unknown_code() {
        let msg = "*~/***/XYZ";
        assert!(decode(msg.to_string()).is_err());
    }

    #[test]
    fn decode_message() {
        assert_eq!(
            decode(get_content_as_string("rsc/message")),
            Ok("ATTAQUEZ L ATELIER DES LUTINS\nDETRUISEZ LES\nNE LAISSEZ PERSONNE FUIR\nVECNA".to_string())
        );
    }

    fn get_content_as_string(path: &str) -> String {
        fs::read_to_string(path)
            .map_err(|_| "Erreur lors de la lecture du fichier")
            .map(|content| content.trim().to_string())
            .unwrap()
    }
}