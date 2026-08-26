// ==========================================================================
// api.js - one place that knows how to talk to the backend.
// Every other JS file calls functions from here instead of using fetch()
// directly. If the backend URL ever changes, this is the only line to edit.
// ==========================================================================

const API_BASE_URL = "https://localhost:7101/api";

/**
 * Internal helper: performs a fetch call, throws a readable Error on failure,
 * and returns parsed JSON (or null for 204 No Content).
 */
async function request(path, options = {}) {
  const response = await fetch(`${API_BASE_URL}${path}`, {
    headers: { "Content-Type": "application/json" },
    ...options,
  });

  if (response.status === 204) return null;

  const isJson = response.headers.get("content-type")?.includes("application/json");
  const body = isJson ? await response.json() : null;

  if (!response.ok) {
    const message = body?.message || `Request failed with status ${response.status}`;
    throw new Error(message);
  }

  return body;
}

const Api = {
  // ---------- Lookups ----------
  getCategories: () => request("/lookups/categories"),
  getLocations: () => request("/lookups/locations"),

  // ---------- Assets ----------
  getAssets: (filters = {}) => {
    const qs = new URLSearchParams(Object.entries(filters).filter(([, v]) => v));
    return request(`/assets${qs.toString() ? `?${qs}` : ""}`);
  },
  getAsset: (id) => request(`/assets/${id}`),
  createAsset: (dto) => request("/assets", { method: "POST", body: JSON.stringify(dto) }),
  updateAsset: (id, dto) => request(`/assets/${id}`, { method: "PUT", body: JSON.stringify(dto) }),
  deleteAsset: (id) => request(`/assets/${id}`, { method: "DELETE" }),

  // ---------- Inspections ----------
  getInspections: (filters = {}) => {
    const qs = new URLSearchParams(Object.entries(filters).filter(([, v]) => v));
    return request(`/inspections${qs.toString() ? `?${qs}` : ""}`);
  },
  getInspection: (id) => request(`/inspections/${id}`),
  createInspection: (dto) => request("/inspections", { method: "POST", body: JSON.stringify(dto) }),

  // ---------- Work Orders ----------
  getWorkOrders: (filters = {}) => {
    const qs = new URLSearchParams(Object.entries(filters).filter(([, v]) => v));
    return request(`/workorders${qs.toString() ? `?${qs}` : ""}`);
  },
  getWorkOrder: (id) => request(`/workorders/${id}`),
  createWorkOrder: (dto) => request("/workorders", { method: "POST", body: JSON.stringify(dto) }),
  updateWorkOrder: (id, dto) => request(`/workorders/${id}`, { method: "PUT", body: JSON.stringify(dto) }),
  updateWorkOrderStatus: (id, dto) => request(`/workorders/${id}/status`, { method: "PATCH", body: JSON.stringify(dto) }),
  deleteWorkOrder: (id) => request(`/workorders/${id}`, { method: "DELETE" }),
};

/** Shows a small dismissible toast in the top-right corner. */
function showToast(message, variant = "success") {
  const host = document.getElementById("toastHost");
  if (!host) return;

  const el = document.createElement("div");
  el.className = `toast align-items-center text-white bg-${variant === "error" ? "danger" : variant === "info" ? "secondary" : "success"} border-0 mb-2`;
  el.setAttribute("role", "alert");
  el.innerHTML = `
    <div class="d-flex">
      <div class="toast-body">${message}</div>
      <button type="button" class="btn-close btn-close-white me-2 m-auto" data-bs-dismiss="toast"></button>
    </div>`;
  host.appendChild(el);
  const toast = new bootstrap.Toast(el, { delay: 4000 });
  toast.show();
  el.addEventListener("hidden.bs.toast", () => el.remove());
}

/** Escapes text before dropping it into innerHTML, to avoid HTML injection from stored notes/names. */
function escapeHtml(str) {
  if (str === null || str === undefined) return "";
  return String(str)
    .replaceAll("&", "&amp;")
    .replaceAll("<", "&lt;")
    .replaceAll(">", "&gt;")
    .replaceAll('"', "&quot;");
}

function formatDate(value) {
  if (!value) return "—";
  const d = new Date(value);
  return d.toLocaleDateString("en-CA", { year: "numeric", month: "short", day: "numeric" });
}

function formatCurrency(value) {
  if (value === null || value === undefined) return "—";
  return new Intl.NumberFormat("en-CA", { style: "currency", currency: "CAD" }).format(value);
}

function pillClass(value) {
  return `pill pill-${String(value).toLowerCase()}`;
}
