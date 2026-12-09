module Tests

open System
open System.IO
open PortalDetector.Portal
open Xunit

let private stringToState (str: string) : State =
    match str.ToUpper() with
    | "DORMANT"   -> DORMANT
    | "RÉVEIL"    -> RÉVEIL
    | "OUVERTURE" -> OUVERTURE
    | "STABLE"    -> STABLE
    | "DANGER"    -> DANGER
    | _           -> failwithf "La chaîne '%s' ne correspond à aucun état valide." str

[<Theory>]
[<InlineData("-12 -12 -12", "DORMANT")>]
[<InlineData("0 0 0", "DORMANT")>]
[<InlineData("-8 -8 -8", "DORMANT")>]
[<InlineData("1 1 1", "STABLE")>]
[<InlineData("10 10 10", "STABLE")>]
[<InlineData("19 19 19", "STABLE")>]
[<InlineData("4 2 0", "STABLE")>]
[<InlineData("8 2 10", "STABLE")>]
[<InlineData("-5 -10 -20", "STABLE")>]
[<InlineData("-12 -8 -4", "RÉVEIL")>]
[<InlineData("-3 0 3", "RÉVEIL")>]
[<InlineData("-12 -8 -2", "RÉVEIL")>]
[<InlineData("-3 0 8", "OUVERTURE")>]
[<InlineData("5 10 20", "OUVERTURE")>]
[<InlineData("-20 -10 -5", "OUVERTURE")>]
[<InlineData("6 0 -6", "DANGER")>]
[<InlineData("10 5 0", "DANGER")>]
[<InlineData("7 2 -5", "DANGER")>]
[<InlineData("12 6 -2", "DANGER")>]
let ``must detect correct state`` (sequence, expectedState: string) =
    match evaluateStateFor(sequence) with
    | Ok state -> Assert.Equal(stringToState(expectedState), state)
    | Error err -> Assert.Fail(err)
    
[<Theory>]
[<InlineData("-12 -12 -12 1")>]
[<InlineData("0 a 1")>]
[<InlineData("blablabla")>]
let ``fail for invalid sequence`` sequence =
    Assert.True(evaluateStateFor(sequence).IsError)
    
let resultsForFile fileName : Result<State, string> list =
        File.ReadAllLines fileName
            |> Array.toList
            |> List.map evaluateStateFor

let countStates (results: Result<State, string> list) : Map<State, int> =
    results
    |> List.choose (function
        | Ok state -> Some state
        | Error _ -> None)  // Ignore les erreurs
    |> List.countBy id
    |> Map.ofList

let printStateCounts (stateCounts: Map<State, int>) : string =
    let stateNames = function
        | STABLE    -> "STABLE"
        | DORMANT   -> "DORMANT"
        | RÉVEIL    -> "RÉVEIL"
        | OUVERTURE -> "OUVERTURE"
        | DANGER    -> "DANGER"

    stateCounts
    |> Map.toList
    |> List.map (fun (state, count) -> $"{stateNames state}: {count}")
    |> List.sort
    |> String.concat Environment.NewLine

let assertAggregatedResultForFile(fileName: string, expectedResult: string) =
    let results = resultsForFile fileName
    let stateCounts = countStates results

    Assert.Equal(expectedResult, stateCounts |> printStateCounts)
    
[<Fact>]
let ``report for sample file`` () =
    let expectedResult =
        """DANGER: 1
DORMANT: 2
OUVERTURE: 1
RÉVEIL: 3
STABLE: 3""".Trim()
    
    assertAggregatedResultForFile("sample", expectedResult)
    
[<Fact>]
let ``report for measures file`` () =
    let expectedResult =
        """DANGER: 20043
DORMANT: 20129
OUVERTURE: 19902
RÉVEIL: 19876
STABLE: 20049""".Trim()
    
    assertAggregatedResultForFile("measures", expectedResult)
   

