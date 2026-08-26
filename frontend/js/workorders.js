// ==========================================================================
// workorders.js - drives the Work Orders board page
// ==========================================================================

const STATUS_COLUMNS = [
  { key: "Open", el: "colOpen", count: "countOpen" },
  { key: "InProgress", el: "colInProgress", count: "countInProgress" },
  { key: "OnHold", el: "colOnHold", count: "countOnHold" },
  { key: "Completed", el: "colCompleted", count: "countCompleted" },
];

let assetsCache = [];

document.addEventListener("DOMContentLoaded", init);

async function init() {
  try {
    assetsCache = await Api.getAssets();
    const options = assetsCache
      .map((a) => `<option value="${a.assetId}">${escapeHtml(a.assetTag)} — ${escapeHtml(a.name)}</option>`)
      .join("");
    document.getElementById("filterAsset").insertAdjacentHTML("beforeend", options);
    document.getElementById("woAsset").innerHTML = options;

    await loadWorkOrders();

    document.getElementById("filterAsset").addEventListener("change", loadWorkOrders);
    document.getElementById("filterPriority").addEventListener("change", loadWorkOrders);
  } catch (err) {
    showToast(`Failed to initialize page: ${err.message}`, "error");
  }
}

async function loadWorkOrders() {
  const filters = {
    assetId: document.getElementById("filterAsset").value,
    priority: document.getElementById("filterPriority").value,
  };

  try {
    const workOrders = await Api.getWorkOrders(filters);
    renderBoard(workOrders);
  } catch (err) {
    showToast(`Could not load work orders: ${err.message}`, "error");
  }
}

function renderBoard(workOrders) {
  // Cancelled work orders are hidden from the board by default (they're rare,
  // and don't need a permanent column) but still counted correctly elsewhere.
  STATUS_COLUMNS.forEach(({ key, el, count }) => {
    const items = workOrders.filter((w) => w.status === key);
    document.getElementById(count).textContent = items.length;
    document.getElementById(el).innerHTML = items.length
      ? items.map(renderWoCard).join("")
      : `<div class="text-secondary small py-3 text-center">Nothing here.</div>`;
  });
}

function renderWoCard(w) {
  const nextStatusOptions = ["Open", "InProgress", "OnHold", "Completed", "Cancelled"]
    .map((s) => `<option value="${s}" ${s === w.status ? "selected" : ""}>${formatStatusLabel(s)}</option>`)
    .join("");

  return `
    <div class="wo-card">
      <div class="d-flex justify-content-between align-items-start">
        <span class="nameplate">${escapeHtml(w.workOrderNumber)}</span>
        <span class="${pillClass(w.priority)}">${w.priority}</span>
      </div>
      <div class="wo-title">${escapeHtml(w.title)}</div>
      <div class="small text-secondary mb-2">${escapeHtml(w.assetName)} · ${escapeHtml(w.assetTag)}</div>
      ${w.assignedTo ? `<div class="small mb-1"><i class="bi bi-person"></i> ${escapeHtml(w.assignedTo)}</div>` : ""}
      ${w.dueDate ? `<div class="small mb-2"><i class="bi bi-calendar-event"></i> Due ${formatDate(w.dueDate)}</div>` : ""}
      <select class="form-select form-select-sm" onchange="changeStatus(${w.workOrderId}, this.value)">
        ${nextStatusOptions}
      </select>
    </div>`;
}

async function changeStatus(workOrderId, newStatus) {
  let actualCost = null;

  if (newStatus === "Completed") {
    const input = prompt("Actual cost for this work order? (leave blank to skip)");
    if (input !== null && input.trim() !== "") {
      const parsed = Number(input);
      if (!Number.isNaN(parsed)) actualCost = parsed;
    }
  }

  try {
    await Api.updateWorkOrderStatus(workOrderId, { status: newStatus, actualCost });
    showToast(`Work order moved to ${formatStatusLabel(newStatus)}.`);
    await loadWorkOrders();
  } catch (err) {
    showToast(err.message, "error");
    await loadWorkOrders(); // re-sync the dropdown to the real status
  }
}

// ---------------- Create form ----------------

function openWorkOrderForm() {
  document.getElementById("workOrderForm").reset();
  new bootstrap.Modal(document.getElementById("workOrderFormModal")).show();
}

async function submitWorkOrderForm() {
  const assetId = Number(document.getElementById("woAsset").value);
  const title = document.getElementById("woTitle").value.trim();

  if (!assetId || !title) {
    showToast("Asset and title are required.", "error");
    return;
  }

  const dto = {
    assetId,
    title,
    description: document.getElementById("woDescription").value.trim() || null,
    priority: document.getElementById("woPriority").value,
    assignedTo: document.getElementById("woAssignedTo").value.trim() || null,
    dueDate: document.getElementById("woDueDate").value || null,
    estimatedCost: document.getElementById("woEstCost").value || null,
  };

  try {
    await Api.createWorkOrder(dto);
    showToast("Work order created.");
    bootstrap.Modal.getInstance(document.getElementById("workOrderFormModal")).hide();
    await loadWorkOrders();
  } catch (err) {
    showToast(err.message, "error");
  }
}

function formatStatusLabel(value) {
  return String(value).replace(/([a-z])([A-Z])/g, "$1 $2");
}
