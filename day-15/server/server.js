import express from "express";
import cors from "cors";
import cookieParser from "cookie-parser";

const app = express();
app.use(cors());
app.use(express.json());
app.use(cookieParser());

const PORT = 3000;

function isPremium(req) {
    return (
        req.query.premium === "true" ||
        req.headers["x-elf-premium"] === "true" ||
        req.cookies.premium === "true"
    );
}

function sleep(ms) {
    return new Promise(resolve => setTimeout(resolve, ms));
}

const locations = {
    "Atelier Central": {x: 0, y: 0},
    "Village des Lutins": {x: 3, y: 4},
    "Forêt Boréale": {x: -4, y: 2},
    "Montagne Glacée": {x: 5, y: -3},
    "Port des Traîneaux": {x: -2, y: -4}
};

const ads = [
    "🎁 OFFRE LIMITÉE : Jouets sponsorisés prioritaires",
    "🛷 ElfExpress™ - Passez Premium maintenant",
    "✨ Boost magique x3 - Cliquez pour améliorer vos routes"
];

function distance(a, b) {
    return Math.sqrt((a.x - b.x) ** 2 + (a.y - b.y) ** 2);
}

app.get("/api/locations", (req, res) => {
    res.json(Object.keys(locations));
});

app.post("/api/route", async (req, res) => {
    const premium = isPremium(req);
    if (!premium) await sleep(3000);

    const {from, to} = req.body;
    if (!locations[from] || !locations[to]) {
        return res.status(400).json({error: "Lieu inconnu"});
    }

    const dist = distance(locations[from], locations[to]).toFixed(2);

    res.json({
        from,
        to,
        distance: premium ? `${dist} km` : `${(dist * 1.3).toFixed(2)} km`,
        duration: `${Math.ceil(dist * (premium ? 2 : 3))} minutes`,
        path: [from, to],
        ad: premium ? null : ads[Math.floor(Math.random() * ads.length)],
        tier: premium ? "premium" : "free"
    });
});

app.listen(PORT, () => {
    console.log("ElfCloud RoutePlanner API running on http://localhost:3000");
});
