import {createRover, execute, Rover, ScanResult, toString} from "../src/rover";

describe("Rover - évolution de la position", () => {
    let rover: Rover;

    beforeEach(() => {
        rover = createRover();
    });

    function assertResultForCommands(commands: string, expectedLocation: string, expectScanResult: ScanResult) {
        const result = execute(rover, commands)

        expect(toString(result.rover)).toBe(expectedLocation);
        expect(result.lastScan).toBe(expectScanResult);
    }

    it("should start at origin facing North", () => {
        assertResultForCommands("", "(0, 0) North", "SAFE");
    });

    it("should move forward when facing North", () => {
        assertResultForCommands("M", "(0, 1) North", "DANGER");
    });

    it("should turn right and move east", () => {
        assertResultForCommands("RM", "(1, 0) East", "DANGER");
    });

    it("should turn left and move west", () => {
        assertResultForCommands("LM", "(-1, 0) West", "DANGER");
    });

    it("should move backward correctly when facing North", () => {
        assertResultForCommands("B", "(0, -1) North", "DANGER");
    });

    it("should follow a complex sequence of commands", () => {
        assertResultForCommands("MMRMMLM", "(2, 3) North", "DANGER");
    });

    it("teleportation should reset position to origin", () => {
        assertResultForCommands("MMRMMT", "(0, 0) East", "SAFE");
    });

    it("scanning should not change the position", () => {
        assertResultForCommands("MMS", "(0, 2) North", "DANGER");
    });

    // Reproduit le Bug CQS
    // NNNN -> 0,4
    it("getPosition should not change position", () => {
        assertResultForCommands("MMMM", "(0, 4) North", "SAFE");
    });
});