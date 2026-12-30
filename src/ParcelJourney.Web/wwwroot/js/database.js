export { show } from "./scroll.js";

const maxRows = 100;

let engine;
let database;

// The database lives in memory, so every visit starts with fresh tables
export async function open(setupSql) {
    engine ??= await loadEngine();
    database?.close();
    database = new engine.Database();
    database.run(setupSql);
    database.run("PRAGMA query_only = ON");
}

export function query(sql) {
    let statement;

    try {
        statement = database.prepare(sql);
        const rows = [];

        while (rows.length < maxRows && statement.step()) {
            rows.push(statement.get().map(value => value === null ? "NULL" : String(value)));
        }

        return { columns: statement.getColumnNames(), rows, error: null };
    } catch (error) {
        return { columns: [], rows: [], error: error.message ?? String(error) };
    } finally {
        statement?.free();
    }
}

// Adds a word where the cursor is, with a space before it when needed
export function insert(input, word) {
    const before = input.value.slice(0, input.selectionStart);
    const space = before === "" || /[\s(']$/.test(before) ? "" : " ";
    input.setRangeText(space + word, input.selectionStart, input.selectionEnd, "end");
    input.dispatchEvent(new Event("input", { bubbles: true }));
}

function loadEngine() {
    const folder = new URL("../lib/sql.js/", import.meta.url).href;

    return new Promise((resolve, reject) => {
        const script = document.createElement("script");
        script.src = `${folder}sql-wasm.js`;
        script.onload = () => initSqlJs({ locateFile: file => folder + file }).then(resolve, reject);
        script.onerror = () => reject(new Error("The database did not load."));
        document.head.append(script);
    });
}
