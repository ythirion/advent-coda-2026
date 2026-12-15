
const API = "http://localhost:3000/api";

const from = document.getElementById("from");
const to = document.getElementById("to");
const out = document.getElementById("output");
const premiumToggle = document.getElementById("premiumToggle");

const modal = document.getElementById("adModal");
const adText = document.getElementById("adText");
const closeAd = document.getElementById("closeAd");
const cta = document.getElementById("cta");

fetch(`${API}/locations`)
  .then(r => r.json())
  .then(locs => {
    locs.forEach(l => {
      from.add(new Option(l, l));
      to.add(new Option(l, l));
    });
  });

function showAd(ad) {
  adText.textContent = ad;
  modal.classList.remove("hidden");
}

function spawnExtraAd() {
  // Dark pattern: closing spawns another modal shortly after
  setTimeout(() => {
    modal.classList.remove("hidden");
  }, 600);
}

closeAd.onclick = () => {
  modal.classList.add("hidden");
  spawnExtraAd();
};

cta.onclick = () => {
  alert("✨ Félicitations ! Offre Premium bientôt disponible ✨");
  modal.classList.add("hidden");
};

document.getElementById("compute").onclick = async () => {
  out.textContent = "Calcul en cours…";
  const res = await fetch(`${API}/route?premium=${premiumToggle.checked}`, {
    method: "POST",
    headers: { "Content-Type": "application/json" },
    body: JSON.stringify({ from: from.value, to: to.value })
  });

  const data = await res.json();
  out.textContent = JSON.stringify(data, null, 2);

  if (data.ad) {
    showAd(data.ad);
  }
};
