import { useEffect, useState } from "react";
import "./App.css";

type Fruit = {
  gyumolcsid: number;
  nev: string;
  megjegyzes: string;
  nev_eng: string;
  alt_szoveg: string;
  src: string;
};

function App() {
  const [fruits, setFruits] = useState<Fruit[]>([]);
  const [error, setError] = useState<string | null>(null);
  const [editId, setEditId] = useState<number | null>(null);
  const [editData, setEditData] = useState<Partial<Fruit>>({});
  const [showDialog, setShowDialog] = useState(false);
  const [newFruit, setNewFruit] = useState<Partial<Fruit>>({
    nev: "",
    megjegyzes: "",
    nev_eng: "",
    alt_szoveg: "",
    src: "",
  });

  useEffect(() => {
    const load = async () => {
      try {
        const res = await fetch("http://localhost:3000/fruits");
        if (!res.ok) {
          throw new Error("Failed to load fruits");
        }
        const data = (await res.json()) as Fruit[];
        setFruits(data);
      } catch (err) {
        setError((err as Error).message);
      }
    };
    load();
  }, []);

  const handleEdit = (fruit: Fruit) => {
    setEditId(fruit.gyumolcsid);
    setEditData(fruit);
  };

  const handleSave = async () => {
    try {
      const res = await fetch(`http://localhost:3000/fruits/${editId}`, {
        method: "PUT",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify(editData),
      });
      if (!res.ok) throw new Error("Failed to update fruit");
      setFruits(
        fruits.map((f) =>
          f.gyumolcsid === editId ? { ...f, ...editData } : f,
        ),
      );
      setEditId(null);
    } catch (err) {
      setError((err as Error).message);
    }
  };

  const handleDelete = async (gyumolcsid: number) => {
    try {
      const res = await fetch(`http://localhost:3000/fruits/${gyumolcsid}`, {
        method: "DELETE",
      });
      if (!res.ok) throw new Error("Failed to delete fruit");
      setFruits(fruits.filter((f) => f.gyumolcsid !== gyumolcsid));
    } catch (err) {
      setError((err as Error).message);
    }
  };
  const handleCreate = () => {
    setShowDialog(true);
  };

  const handleCreateSubmit = async () => {
    try {
      if (
        !newFruit.nev ||
        !newFruit.megjegyzes ||
        !newFruit.nev_eng ||
        !newFruit.alt_szoveg ||
        !newFruit.src
      ) {
        setError("All fields are required");
        return;
      }
      const res = await fetch("http://localhost:3000/fruits", {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify(newFruit),
      });
      if (!res.ok) throw new Error("Failed to create fruit");
      const data = (await res.json()) as { fruitId: number };
      setFruits([
        ...fruits,
        { gyumolcsid: data.fruitId, ...newFruit } as Fruit,
      ]);
      setShowDialog(false);
      setNewFruit({
        nev: "",
        megjegyzes: "",
        nev_eng: "",
        alt_szoveg: "",
        src: "",
      });
    } catch (err) {
      setError((err as Error).message);
    }
  };

  return (
    <>
      <div className="header">
        <h1>Fruits</h1>
        <button className="btnCreate" onClick={handleCreate}>
          + Create New
        </button>
      </div>
      {error && <p className="error">{error}</p>}
      {showDialog && (
        <div className="dialogOverlay" onClick={() => setShowDialog(false)}>
          <div className="dialog" onClick={(e) => e.stopPropagation()}>
            <h2>Create New Fruit</h2>
            <div className="dialogForm">
              <div className="formGroup">
                <label>Name (Hungarian)</label>
                <input
                  type="text"
                  value={newFruit.nev || ""}
                  onChange={(e) =>
                    setNewFruit({ ...newFruit, nev: e.target.value })
                  }
                  placeholder="e.g., Alma"
                />
              </div>
              <div className="formGroup">
                <label>Description</label>
                <input
                  type="text"
                  value={newFruit.megjegyzes || ""}
                  onChange={(e) =>
                    setNewFruit({ ...newFruit, megjegyzes: e.target.value })
                  }
                  placeholder="e.g., Red and sweet"
                />
              </div>
              <div className="formGroup">
                <label>Name (English)</label>
                <input
                  type="text"
                  value={newFruit.nev_eng || ""}
                  onChange={(e) =>
                    setNewFruit({ ...newFruit, nev_eng: e.target.value })
                  }
                  placeholder="e.g., Apple"
                />
              </div>
              <div className="formGroup">
                <label>Alt Text</label>
                <input
                  type="text"
                  value={newFruit.alt_szoveg || ""}
                  onChange={(e) =>
                    setNewFruit({ ...newFruit, alt_szoveg: e.target.value })
                  }
                  placeholder="e.g., A red apple"
                />
              </div>
              <div className="formGroup">
                <label>Image URL</label>
                <input
                  type="text"
                  value={newFruit.src || ""}
                  onChange={(e) =>
                    setNewFruit({ ...newFruit, src: e.target.value })
                  }
                  placeholder="e.g., /apple.png"
                />
              </div>
            </div>
            <div className="dialogActions">
              <button className="btnSave" onClick={handleCreateSubmit}>
                Create
              </button>
              <button
                className="btnCancel"
                onClick={() => setShowDialog(false)}
              >
                Cancel
              </button>
            </div>
          </div>
        </div>
      )}
      <table>
        <thead>
          <tr>
            <th>Name</th>
            <th>Description</th>
            <th>Name_eng</th>
            <th>Alt_text</th>
            <th>Img</th>
            <th>Actions</th>
          </tr>
        </thead>
        <tbody>
          {fruits.map((fruit) => (
            <tr key={fruit.gyumolcsid}>
              <td>
                {editId === fruit.gyumolcsid ? (
                  <input
                    value={editData.nev || ""}
                    onChange={(e) =>
                      setEditData({ ...editData, nev: e.target.value })
                    }
                  />
                ) : (
                  fruit.nev
                )}
              </td>
              <td>
                {editId === fruit.gyumolcsid ? (
                  <input
                    value={editData.megjegyzes || ""}
                    onChange={(e) =>
                      setEditData({ ...editData, megjegyzes: e.target.value })
                    }
                  />
                ) : (
                  fruit.megjegyzes
                )}
              </td>
              <td>
                {editId === fruit.gyumolcsid ? (
                  <input
                    value={editData.nev_eng || ""}
                    onChange={(e) =>
                      setEditData({ ...editData, nev_eng: e.target.value })
                    }
                  />
                ) : (
                  fruit.nev_eng
                )}
              </td>
              <td>
                {editId === fruit.gyumolcsid ? (
                  <input
                    value={editData.alt_szoveg || ""}
                    onChange={(e) =>
                      setEditData({ ...editData, alt_szoveg: e.target.value })
                    }
                  />
                ) : (
                  fruit.alt_szoveg
                )}
              </td>
              <td>
                <img
                  src={fruit.src}
                  alt={fruit.alt_szoveg}
                  width={64}
                  onError={(e) => {
                    (e.target as HTMLImageElement).src = "/no-image.svg";
                  }}
                />
              </td>
              <td>
                {editId === fruit.gyumolcsid ? (
                  <>
                    <button className="btnSave" onClick={handleSave}>
                      Save
                    </button>
                    <button
                      className="btnCancel"
                      onClick={() => setEditId(null)}
                    >
                      Cancel
                    </button>
                  </>
                ) : (
                  <>
                    <button
                      className="btnEdit"
                      onClick={() => handleEdit(fruit)}
                    >
                      Edit
                    </button>
                    <button
                      className="btnDelete"
                      onClick={() => handleDelete(fruit.gyumolcsid)}
                    >
                      Delete
                    </button>{" "}
                  </>
                )}
              </td>
            </tr>
          ))}
        </tbody>
      </table>
    </>
  );
}

export default App;
