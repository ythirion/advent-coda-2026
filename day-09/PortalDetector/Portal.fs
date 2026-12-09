namespace PortalDetector

open System

module Portal =
    type State = | DORMANT | RÉVEIL | OUVERTURE | STABLE | DANGER
    type Sequence = { Measure1: int16; Measure2 : int16; Measure3: int16 } with
       member this.Measures() = [this.Measure1; this.Measure2; this.Measure3]

    let private areAllMeasuresEqual(sequence: Sequence) =
        sequence.Measures() |> List.distinct |> fun d -> d.Length = 1
        
    let private areAllMeasuresPositive(sequence: Sequence) =
        sequence.Measures() |> List.forall(fun x -> x > 0s)
        
    let private deltaFor(sequence: Sequence) =
        List.max(sequence.Measures()) - List.min(sequence.Measures())
        
    let private isGrowing(sequence: Sequence) =
        sequence.Measures() |> List.sort |> fun sorted -> sorted = sequence.Measures()
        
    let private isSharpDrop(sequence: Sequence) =
        sequence.Measure1 > 0s && sequence.Measure3 <= sequence.Measure1 - 6s
        
    let private toSequence(str: string) : Result<Sequence, string> =
        let parts = str.Split(" ")
        if parts.Length = 3 then
            match (Int16.TryParse parts.[0], Int16.TryParse parts.[1], Int16.TryParse parts.[2]) with
            | (true, m1), (true, m2), (true, m3) -> Ok { Measure1 = m1; Measure2 = m2; Measure3 = m3 }
            | _ -> Error "Une ou plusieurs parties ne sont pas des entiers valides."
        else Error "La chaîne doit contenir exactement 3 entiers séparés par un espace."

    let private interpretSequence (sequence: Sequence) : Result<State, string> =
        let measuresEqual, measuresPositive, growing, delta, sharpDrop =
            areAllMeasuresEqual sequence, areAllMeasuresPositive sequence, isGrowing sequence, deltaFor sequence, isSharpDrop sequence

        match measuresEqual, measuresPositive, growing, sharpDrop with
        | true, false, _, _ -> Ok DORMANT
        | false, _, true, _ when delta <= 10s -> Ok RÉVEIL
        | false, _, true, _ -> Ok OUVERTURE
        | _, _, _, true -> Ok DANGER
        | _ -> Ok STABLE
        
    let evaluateStateFor (sequence: string) : Result<State, string> =
        match(toSequence sequence) with 
        | Ok sequence -> interpretSequence(sequence)
        | Error message -> Error(message)