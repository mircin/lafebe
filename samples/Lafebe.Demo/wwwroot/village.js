// Draws the big village. What is on the map comes from BigVillageView.razor; here is only the drawing and the pointer.
const maps = new WeakMap();
const names = ["unaware", "indifferent", "undecided", "disbelieves", "believes"];

/** Puts a village on the canvas; draw() has to follow. */
export function show(canvas, page, x, y, ties, people) {
    const isNew = !maps.has(canvas);
    const map = maps.get(canvas) ?? { hover: -1 };
    Object.assign(map, { page, x, y, ties, people, hover: -1, state: null });
    maps.set(canvas, map);
    if (!isNew)
        return;
    const style = getComputedStyle(canvas);
    map.color = Object.fromEntries([...names, "ink", "text", "talk", "line", "line-near"].map(name => [name, style.getPropertyValue("--" + name).trim()]));
    map.font = getComputedStyle(document.body).fontFamily;
    canvas.addEventListener("pointermove", event => {
        const hover = event.pointerType === "touch" ? -1 : nearest(canvas, map, event);
        canvas.style.cursor = hover < 0 ? "" : "pointer";
        if (hover !== map.hover) {
            map.hover = hover;
            later(canvas, map);
        }
    });
    canvas.addEventListener("pointerleave", () => { map.hover = -1; later(canvas, map); });
    canvas.addEventListener("click", event => {
        const person = nearest(canvas, map, event);
        if (person >= 0)
            map.page.invokeMethodAsync("Press", person);
    });
    new ResizeObserver(() => later(canvas, map)).observe(canvas);
}

export function draw(canvas, stances, news, selected, subject, listener, subjectMark, listenerMark) {
    const map = maps.get(canvas);
    if (!map)
        return;
    map.state = { stances, news, selected, subject, listener, subjectMark, listenerMark };
    later(canvas, map);
}

// However often something changes, once for each picture on the screen is enough.
function later(canvas, map) {
    if (map.waiting)
        return;
    map.waiting = true;
    requestAnimationFrame(() => { map.waiting = false; paint(canvas, map); });
}

function nearest(canvas, map, event) {
    const box = canvas.getBoundingClientRect(), x = (event.clientX - box.left) / box.width, y = (event.clientY - box.top) / box.height;
    let best = (18 / box.width) ** 2, found = -1;
    for (let i = 0; i < map.x.length; i++) {
        const distance = (map.x[i] - x) ** 2 + (map.y[i] - y) ** 2;
        if (distance < best) {
            best = distance;
            found = i;
        }
    }
    return found;
}

function paint(canvas, map) {
    const { state, color } = map, width = canvas.clientWidth;
    if (!state || !width)
        return;
    const scale = devicePixelRatio || 1, size = Math.round(width * scale);
    if (canvas.width !== size)
        canvas.width = canvas.height = size;
    const pen = canvas.getContext("2d");
    pen.setTransform(size / width, 0, 0, size / width, 0, 0);
    pen.clearRect(0, 0, width, width);
    const X = i => map.x[i] * width, Y = i => map.y[i] * width;

    const lines = (pairs, stroke, thick, wanted = () => true) => {
        pen.strokeStyle = stroke;
        pen.lineWidth = thick;
        pen.beginPath();
        for (let i = 0; i < pairs.length; i += 2) {
            if (wanted(pairs[i], pairs[i + 1])) {
                pen.moveTo(X(pairs[i]), Y(pairs[i]));
                pen.lineTo(X(pairs[i + 1]), Y(pairs[i + 1]));
            }
        }
        pen.stroke();
    };
    pen.globalAlpha = .55;
    lines(map.ties, color.line, .6);
    pen.globalAlpha = .8;
    lines(state.news, color.talk, 1);
    pen.globalAlpha = 1;
    const near = map.hover >= 0 ? map.hover : state.selected;
    lines(map.ties, color.text, 1.2, (a, b) => a === near || b === near);

    // Every stance has its own shape, as in the small village.
    const r = Math.max(2, width / 230);
    for (let stance = 0; stance < names.length; stance++) {
        pen.fillStyle = pen.strokeStyle = color[names[stance]];
        pen.lineWidth = stance === 3 ? r * .5 : r * .3;
        for (let i = 0; i < map.x.length; i++) {
            if (+state.stances[i] !== stance || i === state.subject)
                continue;
            const x = X(i), y = Y(i);
            pen.beginPath();
            if (stance === 0) {
                pen.arc(x, y, r * .75, 0, 7);
                pen.stroke();
            } else if (stance === 1) {
                pen.moveTo(x - r, y);
                pen.lineTo(x + r, y);
                pen.stroke();
            } else if (stance === 2) {
                pen.arc(x, y, r * .85, 0, 7);
                pen.stroke();
                pen.beginPath();
                pen.arc(x, y, r, -Math.PI / 2, Math.PI / 2);
                pen.fill();
            } else if (stance === 3) {
                pen.moveTo(x - r * .8, y - r * .8);
                pen.lineTo(x + r * .8, y + r * .8);
                pen.moveTo(x + r * .8, y - r * .8);
                pen.lineTo(x - r * .8, y + r * .8);
                pen.stroke();
            } else {
                pen.arc(x, y, r, 0, 7);
                pen.fill();
            }
        }
    }

    const ring = (i, radius, stroke) => {
        pen.strokeStyle = stroke;
        pen.lineWidth = 2;
        pen.beginPath();
        pen.arc(X(i), Y(i), radius, 0, 7);
        pen.stroke();
    };
    pen.fillStyle = color.text;
    pen.beginPath();
    pen.arc(X(state.subject), Y(state.subject), r * 1.4, 0, 7);
    pen.fill();
    ring(state.listener, r * 2, color.talk);
    ring(near, r * 2.6, color.text);

    const taken = [];
    const label = (i, text) => {
        pen.font = `600 13px ${map.font}`;
        const wide = pen.measureText(text).width, x = Math.max(2, Math.min(width - wide - 2, X(i) + 12));
        let y = Math.max(14, Y(i) - 10);
        while (taken.some(other => Math.abs(other.y - y) < 17 && x < other.x + other.wide && other.x < x + wide))
            y += 17;
        taken.push({ x, y, wide });
        pen.lineWidth = 5;
        pen.lineJoin = "round";
        pen.strokeStyle = color.ink;
        pen.strokeText(text, x, y);
        pen.fillStyle = color.text;
        pen.fillText(text, x, y);
    };
    label(state.subject, state.subjectMark);
    label(state.listener, state.listenerMark);
    if (near !== state.subject && near !== state.listener || map.hover >= 0)
        label(near, map.people[near]);
}
