// @ts-ignore
import express, {NextFunction, Request, Response} from "express";
// @ts-ignore
import path from "path";
import {createRover, execute} from "./rover";

const app = express();
const PORT = process.env.PORT ?? 3000;

const PUBLIC = path.join(__dirname, "public");
const PAGE_404 = path.join(PUBLIC, "404.html");

const sendPage404 = (response: Response) =>
    response.status(404).sendFile(PAGE_404);

app.use(express.json());
app.use(express.static(PUBLIC));

let rover = createRover();

const isValidCommands = (commands: unknown): commands is string =>
    typeof commands === "string";

app.post("/execute", (request: Request, response: Response) => {
    const commands = request.body?.commands;

    if (!isValidCommands(commands)) {
        return sendPage404(response);
    }

    rover = execute(rover, commands).rover;

    return response.status(200).json(rover);
});

// Route inconnue → 404 ludique
app.use((_request: Request, response: Response) => sendPage404(response));

// Erreurs (ex. JSON malformé) → 404 ludique, jamais de stack trace exposée
app.use((_error: unknown, _request: Request, response: Response, _next: NextFunction) =>
    sendPage404(response));

export const server = app.listen(PORT, () => console.log(`Rover listening on port ${PORT}`));

// Dans un conteneur, node tourne en PID 1 : sans handler, il ignore SIGTERM
// et `docker stop` attend son timeout avant de le tuer.
const shutdown = () => server.close(() => process.exit(0));

process.on("SIGTERM", shutdown);
process.on("SIGINT", shutdown);
