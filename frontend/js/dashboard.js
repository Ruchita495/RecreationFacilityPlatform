// ==========================================================================
// dashboard.js - populates the landing page stat cards and activity tables.
// ==========================================================================

document.addEventListener("DOMContentLoaded", loadDashboard);

async function loadDashboard() {
  try {
    const [assets, workOrders, inspections] = await Promise.all([
      Api.getAssets(),
      Api.getWorkOrders(),
      Api.getInspections(),
    ]);

    renderStats(assets, workOrders, inspections);
    renderUrgentWorkOrders(workOrders);
    renderRecentInspections(inspections);
  } catch (err) {
    showToast(`Could not load dashboard: ${err.message}`, "error");
  }
}

function renderStats(assets, workOrders, inspections) {
  document.getElementById("statTotalAssets").textContent = assets.length;

  const inRepair = assets.filter((a) => a.status === "InRepair").length;
  document.getElementById("statInRepair").textContent = inRepair;

  const openWo = workOrders.filter((w) => w.status !== "Completed" && w.status !== "Cancelled").length;
  document.getElementById("statOpenWO").textContent = openWo;

  const thirtyDaysAgo = new Date();
  thirtyDaysAgo.setDate(thirtyDaysAgo.getDate() - 30);
  const failedRecently = inspections.filter(
    (i) => i.overallResult === "Fail" && new Date(i.inspectionDate) >= thirtyDaysAgo
  ).length;
  document.getElementById("statFailedInsp").textContent = failedRecently;
}

function renderUrgentWorkOrders(workOrders) {
  const body = document.getElementById("urgentWoBody");
  const priorityRank = { Urgent: 0, High: 1, Medium: 2, Low: 3 };

  const open = workOrders
    .filter((w) => w.status !== "Completed" && w.status !== "Cancelled")
    .sort((a, b) => (priorityRank[a.priority] ?? 9) - (priorityRank[b.priority] ?? 9))
    .slice(0, 6);

  if (open.length === 0) {
    body.innerHTML = `<tr><td colspan="5" class="text-center text-secondary py-4">Nothing open right now.</td></tr>`;
    return;
  }

  body.innerHTML = open
    .map(
      (w) => `
    <tr>
      <td><span class="nameplate">${escapeHtml(w.workOrderNumber)}</span></td>
      <td>${escapeHtml(w.assetName)}</td>
      <td><span class="${pillClass(w.priority)}">${w.priority}</span></td>
      <td><span class="${pillClass(w.status)}">${formatStatusLabel(w.status)}</span></td>
      <td>${formatDate(w.dueDate)}</td>
    </tr>`
    )
    .join("");
}

function renderRecentInspections(inspections) {
  const body = document.getElementById("recentInspBody");
  const recent = [...inspections]
    .sort((a, b) => new Date(b.inspectionDate) - new Date(a.inspectionDate))
    .slice(0, 6);

  if (recent.length === 0) {
    body.innerHTML = `<tr><td colspan="3" class="text-center text-secondary py-4">No inspections yet.</td></tr>`;
    return;
  }

  body.innerHTML = recent
    .map(
      (i) => `
    <tr>
      <td>${escapeHtml(i.assetName)} <span class="nameplate">${escapeHtml(i.assetTag)}</span></td>
      <td><span class="${pillClass(i.overallResult)}">${formatStatusLabel(i.overallResult)}</span></td>
      <td>${formatDate(i.inspectionDate)}</td>
    </tr>`
    )
    .join("");
}

function formatStatusLabel(value) {
  // "NeedsAttention" -> "Needs Attention", "InProgress" -> "In Progress"
  return String(value).replace(/([a-z])([A-Z])/g, "$1 $2");
}
