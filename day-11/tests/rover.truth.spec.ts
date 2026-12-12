import {readFileSync} from "node:fs";
import {createRover, execute, toString} from "../src/rover";

describe("Rover - snapshot test", () => {
    it("should always produce the same final state for the same inputs", () => {
        const commands = readFileSync(
            "./tests/commands",
            "utf-8"
        );

        const rover = createRover();
        const result = execute(rover, commands);

        expect(toString(result.rover)).toBe("(24, 4) East");
        expect(result.lastScan).toBe("SAFE");
    });
});
