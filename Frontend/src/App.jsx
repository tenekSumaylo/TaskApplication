import { useEffect, useState } from "react"; 
import {saveAs} from 'file-saver';
import * as XLSX from 'xlsx';
import { api } from "./Api"; 

export default function App() { 

  const [tasks, setTasks] = useState([]); 
  const [loading, setLoading] = useState(true); 
  const [error, setError] = useState(""); 
  const[title, setTitle] = useState("");
  const[dueDate, setDueDate] = useState("");
  const[saving, setSaving] = useState(false);
  const[editId, setEditId] = useState(null);
  const[editTitle, setEditTitle] = useState("");
  const[editDueDate, setEditDueDate] = useState("");
  const[updating, setUpdating] = useState(false);
  const[toggleBusyId, setToggleBusyId] = useState(null);
  const[deleteBusyId, setDeleteBusyId] = useState(null);
  const[category, setCategory] = useState("");
  const[estimatedHours, setEstimatedHours] = useState(0);
  const[editCategory, setEditCategory] = useState("");
  const[editEstimatedHours, setEditEstimatedHours] = useState(0);

  const sorted = [ ...tasks].sort( (a,b) => {
    if ( a.isDone !== b.isDone) return a.isDone - b.isDone;
    const ad = a.dueDate ? new Date( a.dueDate).getTime() : Infinity;
    const bd = b.dueDate ? new Date(b.dueDate).getTime() : Infinity;
    return ad-bd;
  })

  async function remove(id) {
    try {
      setError("");
      setDeleteBusyId(id);
      await api.deleteTask(id);
      await loadTasks();
    }
    catch(err) {
      setError(err.message ||"Failed to delete task");
    }
    finally {
      setDeleteBusyId(null);
    }
  }

function startEdit(task) {
  setEditId(task.id);
  setEditTitle(task.title ?? "");
  setEditCategory(task.category ?? "");
  setEditEstimatedHours(task.estimatedHours ?? "");

  const d = task.dueDate ? new Date(task.dueDate) : null;
  const ymd = d ? `${d.getFullYear()}-${String(d.getMonth() + 1).padStart(2,"0")}-${String(d.getDate()).padStart(2, "0")}` : "";
  setEditDueDate(ymd);
}

function cancelEdit() {
  setEditId(null);
  setEditTitle("");
  setEditDueDate("");
}

async function ExcelExport() {
  if ( tasks === undefined ) {
    return;
  }

  if ( tasks.length === 0 ) {
    setError("List is empty....");
    return;
  }

  const worksheet = XLSX.utils.json_to_sheet(tasks);
  const workbook = XLSX.utils.book_new();
  XLSX.utils.book_append_sheet(workbook, worksheet, 'Tasks_log');
  const excelBuffer = XLSX.write(workbook, {bookType: 'xlsx', type: 'array'})
  const blob = new Blob([excelBuffer], {type: 'application/octet-stream'});
  saveAs(blob, "Tasklogs.xlsx");
}

async function saveEdit(e, originalTask) {
  e.preventDefault();
  if ( !editTitle.trim()) {
    setError("Title is required");
    return;
  }

  try {
    setUpdating(true);
    setError("");
    console.log(`${originalTask.id}`);
    console.log(`${originalTask.category}`);  

    const payload = {
      title: editTitle.trim(),
      dueDate: editDueDate ? editDueDate : originalTask.dueDate,
      category: editCategory ? editCategory : originalTask.category,
      estimatedHours: editEstimatedHours ? editEstimatedHours : originalTask.estimatedHours,
      isDone: originalTask.isDone,
    };
    console.log("success");
    await api.updateTask(originalTask.id, payload);
    console.log("succeses");
    cancelEdit();
    await loadTasks();
  }
  catch ( err ) {
    setError( err.message || "Failed to update task" );
  }
  finally {
    setUpdating(false);
    console.log("finally 750");
  }
}

async function loadTasks() {
  try {
    setError("");
    setLoading(true);
    const data = await api.getTasks();
    setTasks(data);
  }
  catch (err) {
    console.log("norwen");
    setError(err.message|| "Failed to load tasks");
  } 
  finally {
    setLoading(false);
  }
}

useEffect( () => {
  loadTasks(); 
}, []);

async function handleAdd(e) {
  e.preventDefault();
  if ( !title.trim()) {
    setError("Title is required");
    return;
  }
  try {
    setSaving(true);
    setError("");

    await api.createTask( {
      title: title.trim(),
      isDone: false,
      dueDate: dueDate || null,
      category: category,
      estimatedHours: estimatedHours || 0
    });

    setTitle("");
    setDueDate("");
    await loadTasks();
  }
  catch ( err ) {
    setError(err.message || "Failed to create task");
  }
  finally {
    setSaving(false);
  }
}

async function toggleDone(task) {
  try {
    setError("");
    setToggleBusyId(task.id);
    await api.updateTask(task.id, {title: task.title, isDone: !task.isDone, dueDate: task.dueDate || null, category: task.category ?? "N/a", estimatedHours: task.estimatedHours});
    await loadTasks();
  }
  catch (err) {
    setError(err.message||"Failed to update task");
  }
  finally {
    setToggleBusyId(null);
  }
}
  

  return ( 
    <div className="min-h-screen bg-gray-100 text-gray-900"> 
      <header className="max-w-3xl mx-auto p-6">
        <h1 className="text-3xl font-bold">Tasks</h1>
        <p className="text-gray-600">Create a task and it will appear below</p>
      </header>
      <div className="flex justify-center" >
        <button onClick={ExcelExport} className="w-3xs bg-green-600 rounded-xl text-white align align-middle content content-center h-10">Export to Excel</button>
      </div>

      <main className="max-w-4xl mx-auto p-6 space-y-6">
        <form onSubmit={handleAdd} className="bg-white rounded-2xl shadow p-4 flex flex-wrap gap-3 items-end">
          <div className="flex-1 min-w-56">
            <label className="block text-sm text-gray-600 mb-1">Title*</label>
            <input className="w-full rounded-xl border border-gray-300 px-3 py-2 outline-none focus:ring-2 focus:ring-blue-500" 
                placeholder="Learn CRUD" value={title} onChange={ (e) => setTitle(e.target.value)}/>
          </div>

          <div>
            <label className="block text-sm text-gray-600 mb-1">Due date</label>
            <input type="date" className="rounded-xl border border-gray-300 px-3 py-2 outline-none focus:ring-2
              focus:ring-blue-500" value={dueDate} onChange={(e) => setDueDate(e.target.value)}/>
          </div>
          <div>
            <label className="block text-sm text-gray-600 mb-1">Category</label>
            <input type="text" className="rounded-xl border border-gray-300 px-3 py-2 outline-none focus:ring-2 focus:ring-blue-500"
              value={category} onChange={ (e) => setCategory(e.target.value)} required placeholder="Enter category"/>
          </div>

          <div>
            <label className="block text-sm text-gray-600 mb-1">Estimated Hours</label>
            <input className="w-full rounded-xl border border-gray-300 px-3 py-2 outline-none focus:ring-2 focus:ring-blue-500" type="number" onChange={ (e) => setEstimatedHours(e.target.value)} value={estimatedHours} min="0" max="100" step="1"/>
          </div>



          <button type="submit" disabled={saving} 
          className={`rounded-xl px-4 py-2 text-white ${saving ? "bg-blue-400" : "bg-blue-600 hover:bg-blue-700"}`}>{saving ? "Adding..." : "Add"}</button>
        </form>

        {error && (
          <div className="bg-red-50 border border-red-200 text-red-700 rounded-xl p-3">
            {error}
          </div>
        )}
        {loading && <div className="text-gray-600">Loading.....</div>}

        <ul className="bg-white rounded-2xl shadow divide-y divide-gray-100">
          {(sorted ?? tasks).length === 0 && !loading && (
            <li className="p-4 text-gray-500">No tasks found</li>
          )}
          {
            (sorted??tasks).map((task) =>  
              {
                const isEditing = editId === task.id;
                const rowBusy = toggleBusyId === task.id || deleteBusyId ===task.id
                return (<li key={task.id} className="p-4 flex items-center gap-3">
                  <input type="checkbox" className="size-5 accent-blue-600" checked={task.isDone}
                    onChange={() => toggleDone(task)} disabled={rowBusy||isEditing} aria-label={`Toggle${task.title}`}/>
                    <div className="flex-1 accent-blue-600">
                      {!isEditing ? (
                        <>
                          <div className={`font-medium ${task.isDone ? "line-through text-gray-400" : ""}`}>
                            {task.title}
                          </div>
                          <div className={`font-medium ${task.isDone ? "line-through text-gray-400" : ""}`}>
                            {`Category: ${task.category}`}
                          </div>
                          {task.dueDate && (
                            <div className={`${ task.isDone ? "line-through text-gray-400" : "text-sm text-gray-500"}`}>
                              Due: {new Date(task.dueDate).toLocaleDateString()}
                            </div>
                          )}


                          <div className={`${ task.isDone ? "line-through text-gray-400" : "text-sm text-gray-500"}`}>
                            Estimated hour(s): {task.estimatedHours}
                          </div>
                        
                        </>
                      ) :  (
                        <div className="flex flex-wrap gap-3">
                          <input className="rounded-xl border border-gray-300 px-3 py-2 outline-none focus:ring-2 focus:ring-blue-500 min-w-56 flex-1"
                          value={editTitle} onChange={(e) => setEditTitle(e.target.value)} placeholder="Title" disabled={updating} required/>

                          <input type="date" className="rounded-xl border border-gray-300 px-3 py-2 outline-none focus:ring-2 focus:ring-blue-500"
                          value={editDueDate} onChange={(e) => setEditDueDate(e.target.value)} disabled={updating}/>

                          <input className="rounded-xl border border-gray-300 px-3 py-2 outline-none focus:ring-2 focus:ring-blue-500 min-w-56 flex-1" type="text"
                          value={editCategory} onChange={(e) => setEditCategory(e.target.value)} disabled={updating} placeholder="Edit category" required/>

                          <input type="number" className="rounded-xl border border-gray-300 px-3 py-2 outline-none focus:ring-2 focus:ring-blue-500"
                          value={editEstimatedHours} onChange={(e) => setEditEstimatedHours(e.target.value)} disabled={updating}/>
                        </div>
                      )}
                    </div>
                    
                    {!isEditing ? ( 
                      <div className="flex items-center gap-2">
                        <button type="button" onClick={() => startEdit(task)} disabled={rowBusy} className={`rounded-lg px-3 py-1 text-gray-700 ${rowBusy ? 
                          "bg-gray-200 cursor-not-allowed" : "bg-gray-100 hover:bg-gray-200"}`}>
                            Edit
                        </button>

                        <button type="button" onClick={() => {
                          if (confirm(`Delete "${task.title}"?`)){
                            remove(task.id);
                          }
                        }} disabled={rowBusy} className={`rounded-lg px-3 py-1 text-gray-700 ${rowBusy ? "bg-gray-200 cursor-not-allowed" : "bg-gray-100 hover:bg-gray-200"}`}
                          aria-label={`Delete ${task.title}`}>{deleteBusyId===task.id ? "Deleting..." : "Delete"}</button>

                        </div>) : (
                          <div className="flex items-center gap-2">
                            <button type="button" onClick={(e) => saveEdit(e, task)} className="rounded-lg bg-blue-600
                              hover:bg-blue-700 disabled:bg-blue-400 text-white px-3 py-1" disabled={updating}>
                                {updating ? "Saving..." : "Save"}
                            </button>
                            <button type="button" onClick={cancelEdit} className="rounded-lg bg-gray-100 hover:bg-gray-200
                              px-3 py-1 text-gray-700" disabled={updating}>
                                Cancel
                            </button>
                          </div>
                        )}
                </li> )
            })
          }
        </ul>
      </main>
    </div> 
  ); 
} 