package traineau

import org.scalatest.OptionValues
import org.scalatest.OptionValues.convertOptionToValuable
import org.scalatest.funspec.AnyFunSpec
import org.scalatest.matchers.must.Matchers
import traineau.FileUtils.readFile

import scala.language.postfixOps

class ClochetteTest extends AnyFunSpec with Matchers {
  it("returns none for 0, -100, 10_001") {
    Seq(0, -100, 10_001)
      .foreach { n => Clochette.start(n).isEmpty mustBe true }
  }

  it("returns DING for 1") {
    Clochette.start(1).value mustBe Seq("DING")
  }

  it("returns right list for 10") {
    Clochette.start(10).value mustBe
      Seq(
        "DING",
        "DING-DONG",
        "DING",
        "DING-DONG-CLANG",
        "DING",
        "DING-DONG",
        "DING",
        "DING-DONG-CLANG",
        "DING",
        "DING-DONG"
      )
  }

  it("check the program for 10 000") {
    // On charge les données des lutins
    readFile("clochettes")
      // On génère 10 000 sons de clochettes et associe chaque valeur (lutin / program)
      .zip(Clochette.start(10_000).value)
      // On compare qu'on a bien le même résultat que celui des lutins
      .foreach { case (lutin, program) => lutin mustBe program }
  }
}
