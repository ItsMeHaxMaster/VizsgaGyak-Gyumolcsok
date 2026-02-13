import cors from "cors";
import mysql from "mysql2/promise";
import "dotenv/config";
import express from "express";

const app = express();
const PORT = process.env.PORT;

app.use(cors());
app.use(express.json());

const db = mysql.createPool({
  host: process.env.DB_HOST || process.env.HOST || "localhost",
  password: process.env.DB_PASSWORD || process.env.PASSWORD,
  user: process.env.DB_USER || process.env.USER,
  database: process.env.DB_DATABASE || process.env.DATABASE,
});

app.get("/fruits", async (req, res) => {
  try {
    const [rows] = await db.execute("SELECT * FROM gyumolcs");
    res.json(rows);
  } catch (error) {
    res.status(500).json({ message: "Database error", error });
  }
});

app.get("/fruits/:id", async (req, res) => {
  const { id } = req.params;
  try {
    const [rows] = await db.execute(
      "SELECT * FROM gyumolcs WHERE gyumolcsid = ?",
      [id],
    );
    if (rows.length === 0) {
      res.status(404).json({ message: "Fruit not found" });
    } else {
      res.json(rows[0]);
    }
  } catch (error) {
    res.status(500).json({ message: "Database error", error });
  }
});

app.post("/fruits", async (req, res) => {
  const { nev, megjegyzes, nev_eng, alt_szoveg, src } = req.body;
  if (!nev || !megjegyzes || !nev_eng || !alt_szoveg || !src) {
    return res.status(400).json({ message: "Missing required fields" });
  }
  try {
    const [result] = await db.execute(
      "INSERT INTO gyumolcs (nev, megjegyzes, nev_eng, alt_szoveg, src) VALUES (?, ?, ?, ?, ?)",
      [nev, megjegyzes, nev_eng, alt_szoveg, src],
    );
    res.status(201).json({
      message: "Fruit added successfully",
      fruitId: result.insertId,
    });
  } catch (error) {
    res.status(500).json({ message: "Database error", error });
  }
});

app.put("/fruits/:id", async (req, res) => {
  const { id } = req.params;
  const { nev, megjegyzes, nev_eng, alt_szoveg, src } = req.body;
  if (!nev || !megjegyzes || !nev_eng || !alt_szoveg || !src) {
    return res.status(400).json({ message: "Missing required fields" });
  }
  try {
    const [result] = await db.execute(
      "UPDATE gyumolcs SET nev = ?, megjegyzes = ?, nev_eng = ?, alt_szoveg = ?, src = ? WHERE gyumolcsid = ?",
      [nev, megjegyzes, nev_eng, alt_szoveg, src, id],
    );
    if (result.affectedRows === 0) {
      res.status(404).json({ message: "Fruit not found" });
    } else {
      res.status(201).json({ message: "Fruit updated successfully" });
    }
  } catch (error) {
    res.status(500).json({ message: "Database error", error });
  }
});

app.delete("/fruits/:id", async (req, res) => {
  const { id } = req.params;
  try {
    const [result] = await db.execute(
      "DELETE FROM gyumolcs WHERE gyumolcsid = ?",
      [id],
    );
    if (result.affectedRows === 0) {
      res.status(404).json({ message: "Fruit not found" });
    } else {
      res.json({ message: "Fruit deleted successfully" });
    }
  } catch (error) {
    res.status(500).json({ message: "Database error", error });
  }
});

app.get("/erkezes/:gyumolcsid", async (req, res) => {
  const { gyumolcsid } = req.params;
  try {
    const [rows] = await db.execute(
      "SELECT * FROM erkezes WHERE gyumolcsid = ?",
      [gyumolcsid],
    );
    if (rows.length === 0) {
      res.status(404).json({ message: "No deliveries found for this fruit" });
    } else {
      res.json(rows);
    }
  } catch (error) {
    res.status(500).json({ message: "Database error", error });
  }
});

app.listen(PORT, () => {
  console.log(
    `Server is running on port http://localhost:${process.env.PORT}/fruits`,
  );
});