import io.kotest.core.spec.style.StringSpec
import io.kotest.matchers.shouldBe
import java.net.URL
import java.nio.file.Files
import java.nio.file.Path
import java.util.*

class MessageTests : StringSpec({
    "decode the message" {
        fileContent("message")
            .binaryToString() shouldBe """Cher·e ami·e,

L’année dernière, ton aide a été précieuse.
Grâce à toi, Noël a été parfaitement orchestré, les cadeaux livrés à temps, et même les rennes ont suivi le plan sans la moindre confusion.

Mais cette année… les choses sont différentes.

Lors de nos préparatifs, nous avons découvert un monde étrange, dissimulé juste à côté du nôtre.
Un lieu sombre, instable, peuplé de créatures que nous n’avions jamais vues auparavant.
Les lutins l’ont baptisé l’Upside Down.

Depuis cette découverte, des interférences apparaissent : les listes se brouillent, les calendriers se décalent, certains objets disparaissent… puis réapparaissent ailleurs.

Le Père Noël lui-même est inquiet.
Si nous voulons que Noël ait lieu comme prévu, il va falloir composer avec cet univers inconnu.

C’est pour cela que nous avons besoin de toi.
Plus que jamais.

Acceptes-tu de nous aider à préparer Noël en tenant compte de cette nouvelle réalité ?

— Les Lutins (et le Père Noël)""".trimIndent()
    }
})

fun String.binaryToString(): String =
    this.split(" ")
        .map { it.toInt(2).toByte() }
        .toByteArray()
        .toString(Charsets.UTF_8)

private fun fileContent(name: String): String =
    Files.readString(
        Path.of(
            Objects.requireNonNull(getResource(name)).toURI()
        )
    )

private fun getResource(name: String): URL = MessageTests::class.java.classLoader.getResource(name)!!