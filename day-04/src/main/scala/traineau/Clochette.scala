package traineau

object Clochette {
  private val lowerBound = 1
  private val upperBound = 10_000

  private val ding = "DING"
  private val dong = "DONG"
  private val clang = "CLANG"
  private val separator = "-"

  /**
   * Pour chaque nombre de 1 à {@code n}, une mélodie est générée selon
   * les règles elfiques :
   * - "DING" est toujours présent
   * - "DONG" est ajouté si le nombre est pair
   * - "CLANG" est ajouté si le nombre est multiple de 4
   *
   * Si {@code n} est en dehors de la plage supportée, aucune mélodie n'est produite.
   *
   * @param n le nombre maximal de clochettes à jouer
   * @return une {@link Option} contenant la liste des mélodies générées de 1 à {@code n}, ou {@code None} si {@code n} n'est pas valide
   */
  def start(n: Int): Option[Seq[String]] =
    if (isInSupportedRange(n)) Some(songsUntil(n)) else None

  private def isInSupportedRange(n: Int): Boolean =
    n >= lowerBound && n <= upperBound

  private def songsUntil(n: Int): Seq[String] =
    (lowerBound to n).map(i => songFor(i))

  private def songFor(i: Int): String =
    Seq(
      song(_ => true, i, ding),
      song(x => isPair(x), i, dong),
      song(x => isMultipleOf4(x), i, clang)
    ).flatten.mkString(separator)

  private def isPair(i: Int) = i % 2 == 0
  private def isMultipleOf4(i: Int) = i % 4 == 0
  private def isMultipleOf(i: Int, multiple: Int) = i % multiple == 0
  private def song(f: Int => Boolean, i: Int, sound: String) = if (f(i)) Some(sound) else None
}
