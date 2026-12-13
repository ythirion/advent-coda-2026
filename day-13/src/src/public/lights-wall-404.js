class LightsWall404 extends HTMLElement {
    constructor() {
        super();
        const shadow = this.attachShadow({mode: "closed"});

        const alphabet = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
        const message = "MIND FLAYER GO PLAY";
        const colors = ["#ff3b3b", "#ffd93b", "#3bff5a", "#3b7bff"];

        const link = document.createElement("link");

        link.setAttribute("rel", "stylesheet");
        link.setAttribute("href", "/lights-wall-404.css");
        shadow.appendChild(link);

        shadow.innerHTML += `
      <div class="rover">
      <div class="wall">
        <h1>404 - Mind Flayer Not Found</h1>

        <div class="alphabet">
          ${[...alphabet].map(letter => `
            <div class="letter" data-letter="${letter}">
              <div class="bulb"></div>
              ${letter}
            </div>
          `).join("")}
        </div>

        <p>
          The lights know the words.<br />
          You don't need to understand them.
        </p>
      </div>
      <div class="wallu" aria-hidden="true">
        <div class="track left"></div>
        <div class="track right"></div>
        <div class="arm left"></div>
        <div class="arm right"></div>
        <div class="neck"></div>
        <div class="body">
          <span class="charge"><i></i><i></i><i></i><i></i></span>
          <span class="plate">WALL·U</span>
        </div>
        <div class="head">
          <span class="eye"></span><span class="eye"></span>
        </div>
      </div>
      </div>
    `;

        const letters = [...shadow.querySelectorAll(".letter")];
        let step = 0;

        setInterval(() => {
            letters.forEach(l => {
                const bulb = l.querySelector(".bulb");
                bulb.classList.remove("on");
                bulb.style.color = "";
            });

            const char = message[step % message.length];
            if (char !== " ") {
                const target = letters.find(l => l.dataset.letter === char);
                if (target) {
                    const bulb = target.querySelector(".bulb");
                    bulb.classList.add("on");
                    bulb.style.color = colors[step % colors.length];
                }
            }

            step++;
        }, 500);
    }
}

customElements.define("lights-wall-404", LightsWall404);