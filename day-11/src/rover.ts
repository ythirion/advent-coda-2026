export enum Direction { N = "North", S = "South", E = "East", W = "West" }

export type ScanResult = "DANGER" | "SAFE";
type Command = 'L' | 'R' | 'M' | 'B' | 'S' | 'T';

// Immutable types => plus possible d'avoir des bugs d'état
// On va se protéger ainsi du Mind Flayer
export type Location = Readonly<{ x: number, y: number }>
export type Rover = Readonly<{ location: Location, direction: Direction }>

export const createRover = () =>
    ({location: {x: 0, y: 0}, direction: Direction.N});

const turnLeft = (rover: Rover): Rover => {
    const order: Direction[] = [Direction.N, Direction.W, Direction.S, Direction.E];
    const newDirection = order[(order.indexOf(rover.direction) + 1) % 4];

    return {location: rover.location, direction: newDirection};
};

const turnRight = (rover: Rover): Rover => {
    const order: Direction[] = [Direction.N, Direction.E, Direction.S, Direction.W];
    const newDirection = order[(order.indexOf(rover.direction) + 1) % 4];

    return {location: rover.location, direction: newDirection};
};

// Pour éviter la duplication, on déclare les déplacements fonction des directions
// On utilise 1 Record pour être sûr d'être exhaustif.
const deltas: Record<Direction, Location> = {
    [Direction.N]: {x: 0, y: 1},
    [Direction.S]: {x: 0, y: -1},
    [Direction.E]: {x: 1, y: 0},
    [Direction.W]: {x: -1, y: 0},
};

const moveForward = (rover: Rover): Rover => {
    return {
        location: {
            x: rover.location.x + deltas[rover.direction].x,
            y: rover.location.y + deltas[rover.direction].y,
        }, direction: rover.direction
    };
};

const moveBackward = (rover: Rover): Rover => {
    return {
        location: {
            x: rover.location.x - deltas[rover.direction].x,
            y: rover.location.y - deltas[rover.direction].y,
        }, direction: rover.direction
    };
};

const teleport = (rover: Rover): Rover =>
    ({location: {x: 0, y: 0}, direction: rover.direction});

const isSafeAt = (location: Location): boolean =>
    (location.x + location.y) % 4 === 0;

const scan = (rover: Rover): ScanResult =>
    isSafeAt(rover.location) ? "SAFE" : "DANGER";

export const toString = (rover: Rover) =>
    `(${rover.location.x}, ${rover.location.y}) ${rover.direction}`;

const commandMap: Record<Command, (r: Rover) => Rover> = {
    L: r => turnLeft(r),
    R: r => turnRight(r),
    M: r => moveForward(r),
    B: r => moveBackward(r),
    S: r => r,
    T: r => teleport(r),
};

function commandExists(command: string) {
    return command in commandMap;
}

const executeCommand = (rover: Rover, command: string): Rover =>
    commandExists(command)
        ? commandMap[command](rover)
        // Si la commande n'existe pas, on renvoie le Rover tel quel
        : rover;

export const execute = (rover: Rover, commands: string) => {
    const finalRover = [...commands].reduce(executeCommand, rover);

    return {
        rover: finalRover,
        lastScan: scan(finalRover),
    };
};
