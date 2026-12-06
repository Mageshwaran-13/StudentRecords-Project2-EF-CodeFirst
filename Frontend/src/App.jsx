import React, { useEffect, useMemo, useState } from "react";
import api from "./api";

const initials = (name = "") => name.split(" ").filter(Boolean).slice(0, 2).map(x => x[0]).join("").toUpperCase() || "U";

function Brand({ compact = false }) {
  return <div className={`brand ${compact ? "brand-compact" : ""}`}>
    <div className="brand-mark"><span>m</span></div>
    {!compact && <div><strong>meridian</strong><small>ACADEMIC RECORDS</small></div>}
  </div>;
}

function AuthScreen({ onAuth }) {
  const [mode, setMode] = useState("login");
  const [form, setForm] = useState({ name: "", dob: "", designation: "Student", email: "", password: "" });
  const [busy, setBusy] = useState(false);
  const [error, setError] = useState("");
  const update = e => setForm({ ...form, [e.target.name]: e.target.value });

  async function submit(e) {
    e.preventDefault(); setError(""); setBusy(true);
    try {
      const path = mode === "login" ? "/auth/login" : "/auth/register";
      const payload = mode === "login"
        ? { email: form.email, password: form.password }
        : { name: form.name, dob: form.dob, designation: form.designation, email: form.email, password: form.password };
      const { data } = await api.post(path, payload);
      if (mode === "register") {
        setMode("login");
        setError("Account created successfully. Please sign in.");
        setForm({ ...form, password: "" });
      } else onAuth(data);
    } catch (err) {
      setError(err.response?.data?.message || (err.response?.status === 409 ? "An account already exists with this email." : "We couldn't complete that request. Check your details and try again."));
    } finally { setBusy(false); }
  }

  return <main className="auth-shell">
    <section className="auth-art">
      <div className="art-top"><Brand /></div>
      <div className="art-content">
        <div className="eyebrow light"><span className="eyebrow-dot" /> A CLEARER VIEW OF PROGRESS</div>
        <h1>Every achievement<br />has a <em>story.</em></h1>
        <p>A considered space for academic records, meaningful progress, and the people who make it happen.</p>
        <div className="art-quote"><div className="quote-line" /><div><strong>Clarity creates momentum.</strong><span>Your academic journey, thoughtfully organised.</span></div></div>
      </div>
      <div className="art-bottom"><span>LEARN WITH INTENTION</span><span>EST. 2026</span></div>
      <div className="art-orbit orbit-one" /><div className="art-orbit orbit-two" />
    </section>
    <section className="auth-panel">
      <div className="auth-panel-inner">
        <div className="mobile-brand"><Brand /></div>
        <div className="auth-heading">
          <div className="eyebrow">{mode === "login" ? "WELCOME BACK" : "YOUR NEXT CHAPTER"}</div>
          <h2>{mode === "login" ? "Sign in to Meridian" : "Create your account"}</h2>
          <p>{mode === "login" ? "Enter your details to continue to your workspace." : "A few details to get your academic workspace ready."}</p>
        </div>
        <div className="auth-switch">
          <button className={mode === "login" ? "active" : ""} onClick={() => { setMode("login"); setError(""); }}>Sign in</button>
          <button className={mode === "register" ? "active" : ""} onClick={() => { setMode("register"); setError(""); }}>Create account</button>
        </div>
        <form className="auth-form" onSubmit={submit}>
          {mode === "register" && <>
            <label>Full name<input name="name" value={form.name} onChange={update} placeholder="e.g. Alex Morgan" required maxLength="100" /></label>
            <div className="form-grid">
              <label>Date of birth<input type="date" name="dob" value={form.dob} onChange={update} required /></label>
              <label>Account type<select name="designation" value={form.designation} onChange={update}><option>Student</option><option>Teacher</option></select></label>
            </div>
          </>}
          <label>Email address<input type="email" name="email" value={form.email} onChange={update} placeholder="you@example.com" required /></label>
          <label>Password<input type="password" name="password" value={form.password} onChange={update} placeholder="At least 8 characters" required minLength="8" /></label>
          {error && <div className={`notice ${error.includes("successfully") ? "notice-success" : ""}`} role="alert">{error}</div>}
          <button className="btn btn-primary btn-wide" disabled={busy}>{busy ? "Please wait…" : mode === "login" ? "Sign in to workspace" : "Create account"} <span>↗</span></button>
        </form>
        <div className="auth-foot"><span>SECURE ACCESS</span><span>Built for focused learning <b>·</b> 2026</span></div>
      </div>
    </section>
  </main>;
}

function RecordForm({ record, onSave, onCancel, busy }) {
  const [form, setForm] = useState(record || { studentId: "", subject: "", marks: "", grade: "", remarks: "" });
  const change = e => setForm({ ...form, [e.target.name]: e.target.value });
  return <form className="record-form" onSubmit={e => { e.preventDefault(); onSave({ ...form, studentId: Number(form.studentId), marks: Number(form.marks) }); }}>
    {!record && <label>Student ID<input name="studentId" type="number" min="1" value={form.studentId} onChange={change} required placeholder="Enter the student's ID" /></label>}
    <label>Subject<input name="subject" value={form.subject} onChange={change} required maxLength="100" placeholder="e.g. Mathematics" /></label>
    <div className="form-grid">
      <label>Marks (0–100)<input name="marks" type="number" min="0" max="100" step="0.01" value={form.marks} onChange={change} required /></label>
      <label>Grade<input name="grade" value={form.grade} onChange={change} required maxLength="5" placeholder="e.g. A+" /></label>
    </div>
    <label>Remarks <span className="optional">OPTIONAL</span><textarea name="remarks" rows="3" maxLength="500" value={form.remarks || ""} onChange={change} placeholder="Add a short note about performance…" /></label>
    <div className="modal-actions"><button type="button" className="btn btn-quiet" onClick={onCancel}>Cancel</button><button className="btn btn-primary" disabled={busy}>{busy ? "Saving…" : record ? "Save changes" : "Add academic record"}</button></div>
  </form>;
}

function App() {
  const [user, setUser] = useState(() => {
    try { return JSON.parse(localStorage.getItem("sr_user") || "null"); } catch { return null; }
  });
  const [records, setRecords] = useState([]);
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState("");
  const [query, setQuery] = useState("");
  const [modal, setModal] = useState(null);
  const [busy, setBusy] = useState(false);
  const isTeacher = user?.designation === "Teacher";

  function handleAuth(data) {
    localStorage.setItem("sr_token", data.token);
    const profile = { userId: data.userId, name: data.name, email: data.email, designation: data.designation };
    localStorage.setItem("sr_user", JSON.stringify(profile)); setUser(profile);
  }
  function logout() {
    localStorage.removeItem("sr_token"); localStorage.removeItem("sr_user");
    setUser(null); setRecords([]); setModal(null);
  }
  async function loadRecords() {
    setLoading(true); setError("");
    try { const { data } = await api.get("/AcademicRecords"); setRecords(Array.isArray(data) ? data : []); }
    catch (err) {
      if (err.response?.status === 401) logout();
      else setError(err.response?.data?.message || "Unable to load academic records. Please try again.");
    } finally { setLoading(false); }
  }
  useEffect(() => { if (user) loadRecords(); }, [user?.userId]);
  const filtered = useMemo(() => records.filter(r =>
    `${r.subject} ${r.grade} ${r.remarks || ""} ${r.studentId}`.toLowerCase().includes(query.toLowerCase())
  ), [records, query]);
  const average = records.length ? records.reduce((sum, r) => sum + Number(r.marks || 0), 0) / records.length : 0;
  const highCount = records.filter(r => Number(r.marks) >= 75).length;

  async function saveRecord(payload) {
    setBusy(true); setError("");
    try {
      if (modal.type === "edit") await api.put(`/AcademicRecords/${modal.record.recordId}`, {
        subject: payload.subject, marks: payload.marks, grade: payload.grade, remarks: payload.remarks
      });
      else await api.post("/AcademicRecords", payload);
      setModal(null); await loadRecords();
    } catch (err) { setError(err.response?.data?.message || "The record could not be saved."); }
    finally { setBusy(false); }
  }
  async function deleteRecord(record) {
    if (!window.confirm(`Delete the ${record.subject} record? This action cannot be undone.`)) return;
    try { await api.delete(`/AcademicRecords/${record.recordId}`); await loadRecords(); }
    catch (err) { setError(err.response?.data?.message || "The record could not be deleted."); }
  }

  if (!user) return <AuthScreen onAuth={handleAuth} />;

  return <div className="app-shell">
    <aside className="sidebar">
      <Brand />
      <div className="side-label">WORKSPACE</div>
      <div className="nav-item selected"><span className="nav-icon">▦</span><span>Overview</span><span className="nav-indicator" /></div>
      <div className="side-label side-label-lower">YOUR SPACE</div>
      <div className="nav-item"><span className="nav-icon">▤</span><span>Academic records</span></div>
      <div className="sidebar-bottom">
        <div className="help-card"><div className="help-spark">✳</div><strong>Stay on track.</strong><p>Small steps add up to meaningful progress.</p></div>
        <div className="side-user"><div className="avatar">{initials(user.name)}</div><div className="side-user-info"><strong>{user.name}</strong><span>{user.designation}</span></div><button className="logout-icon" onClick={logout} title="Sign out" aria-label="Sign out">↗</button></div>
      </div>
    </aside>
    <main className="main-area">
      <header className="topbar"><div className="breadcrumb">Workspace <span>/</span> <strong>Overview</strong></div><div className="top-actions"><span className="today-label">ACADEMIC WORKSPACE</span><div className="avatar avatar-small">{initials(user.name)}</div></div></header>
      <div className="page-content">
        <div className="welcome-row">
          <div><div className="eyebrow">{isTeacher ? "TEACHER WORKSPACE" : "STUDENT WORKSPACE"} <span className="live-dot" /></div><h1>{isTeacher ? "Good to see you," : "Welcome back,"} <em>{user.name.split(" ")[0]}.</em></h1><p>{isTeacher ? "A clear overview of your students’ academic performance." : "Your progress, all in one considered space."}</p></div>
          {isTeacher && <button className="btn btn-primary" onClick={() => setModal({ type: "create" })}><span className="plus">＋</span> Add record</button>}
        </div>
        {error && <div className="notice page-notice" role="alert">{error}</div>}
        <section className="stats-grid">
          <article className="stat-card stat-featured"><div className="stat-top"><span>{isTeacher ? "RECORDS MANAGED" : "YOUR RECORDS"}</span><span className="stat-icon">▤</span></div><div className="stat-value">{records.length.toString().padStart(2, "0")}</div><div className="stat-foot"><span className="stat-mark">↗</span> {isTeacher ? "Across all students" : "Subjects tracked"}</div></article>
          <article className="stat-card"><div className="stat-top"><span>AVERAGE MARKS</span><span className="stat-icon teal-icon">◌</span></div><div className="stat-value">{records.length ? `${average.toFixed(1)}%` : "—"}</div><div className="stat-foot">Based on available records</div></article>
          <article className="stat-card"><div className="stat-top"><span>{isTeacher ? "STRONG RESULTS" : "MARKS 75%+"}</span><span className="stat-icon gold-icon">✧</span></div><div className="stat-value">{highCount.toString().padStart(2, "0")}</div><div className="stat-foot">Records at 75 marks or above</div></article>
        </section>
        <section className="records-section">
          <div className="section-heading"><div><div className="eyebrow">ACADEMIC OVERVIEW</div><h2>{isTeacher ? "Student records" : "Your academic records"}</h2><p>{isTeacher ? "Review and maintain academic performance across your students." : "A detailed view of your subjects and results."}</p></div><button className="btn btn-outline" onClick={loadRecords}>↻ <span>Refresh</span></button></div>
          <div className="table-toolbar"><div className="table-count"><strong>All records</strong><span>{records.length} total</span></div><div className="search-box"><span>⌕</span><input value={query} onChange={e => setQuery(e.target.value)} placeholder="Search subject, grade…" /></div></div>
          <div className="table-wrap">
            <table><thead><tr><th>SUBJECT</th>{isTeacher && <th>STUDENT ID</th>}<th>MARKS</th><th>GRADE</th><th>REMARKS</th><th>DATE ADDED</th>{isTeacher && <th>ACTIONS</th>}</tr></thead>
              <tbody>
                {loading ? <tr><td colSpan={isTeacher ? 7 : 5} className="empty-state"><div className="loader" />Loading your records…</td></tr>
                : filtered.length === 0 ? <tr><td colSpan={isTeacher ? 7 : 5} className="empty-state"><div className="empty-icon">▤</div><strong>{query ? "No matching records" : "Nothing here just yet"}</strong><span>{query ? "Try a different search term." : isTeacher ? "Add an academic record to get started." : "Your teacher will add academic records here."}</span></td></tr>
                : filtered.map(r => <tr key={r.recordId}><td><div className="subject-cell"><span className="subject-icon">{(r.subject || "S").slice(0,1).toUpperCase()}</span><strong>{r.subject}</strong></div></td>
                  {isTeacher && <td><span className="id-chip">#{r.studentId}</span></td>}
                  <td><div className="mark-cell"><strong>{Number(r.marks).toFixed(1)}</strong><span>/ 100</span></div></td>
                  <td><span className={`grade-pill ${Number(r.marks) >= 75 ? "grade-high" : Number(r.marks) >= 50 ? "grade-mid" : "grade-low"}`}>{r.grade}</span></td>
                  <td className="remarks-cell">{r.remarks || "—"}</td><td className="date-cell">{r.createdAt ? new Date(r.createdAt).toLocaleDateString() : "—"}</td>
                  {isTeacher && <td><div className="row-actions"><button onClick={() => setModal({ type: "edit", record: r })} aria-label={`Edit ${r.subject}`}>✎</button><button onClick={() => deleteRecord(r)} aria-label={`Delete ${r.subject}`}>×</button></div></td>}
                </tr>)}
              </tbody>
            </table>
          </div>
          <div className="table-footer"><span>Showing <strong>{filtered.length}</strong> of <strong>{records.length}</strong> records</span><span className="secure-note">◈ &nbsp;YOUR DATA IS SECURE</span></div>
        </section>
        <footer className="page-footer"><span>MERIDIAN <b>·</b> ACADEMIC RECORDS</span><span>Designed for clarity. Built for progress.</span></footer>
      </div>
    </main>
    {modal && <div className="modal-backdrop" role="presentation" onMouseDown={e => { if (e.target === e.currentTarget) setModal(null); }}><section className="modal-card" role="dialog" aria-modal="true" aria-labelledby="modal-title"><div className="modal-head"><div><div className="eyebrow">{modal.type === "edit" ? "UPDATE DETAILS" : "NEW ENTRY"}</div><h2 id="modal-title">{modal.type === "edit" ? "Edit academic record" : "Add academic record"}</h2></div><button className="modal-close" onClick={() => setModal(null)} aria-label="Close">×</button></div><RecordForm record={modal.record ? { ...modal.record } : null} onSave={saveRecord} onCancel={() => setModal(null)} busy={busy} /></section></div>}
  </div>;
}

export default App;