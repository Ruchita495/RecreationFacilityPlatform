// ==========================================================================
// inspections.js - drives the Inspections page
// ==========================================================================

let assetsCache = [];
let checklistRowCount = 0;

document.addEventListener("DOMContentLoaded", init);

async function init() {
  try {
    assetsCache = await Api.getAssets();
    const options = assetsCache
      .map((a) => `<option value="${a.assetId}">${escapeHtml(a.assetTag)} — ${escapeHtml(a.name)}</option>`)
      .join("");
    document.getElementById("filterAsset").insertAdjacentHTML("beforeend", options);
    document.getElementById("inspAsset").innerHTML = options;

    await loadInspections();

    document.getElementById("filterAsset").addEventListener("change", loadInspections);
    document.getElementById("filterResult").addEventListener("change", loadInspections);
  } catch (err) {
    showToast(`Failed to initialize page: ${err.message}`, "error");
  }
}

async function loadInspections() {
  const filters = {
    assetId: document.getElementById("filterAsset").value,
    result: document.getElementById("filterResult").value,
  };

  try {
    const inspections = await Api.getInspections(filters);
    renderInspectionsTable(inspections);
  } catch (err) {
    showToast(`Could not load inspections: ${err.message}`, "error");
  }
}

function renderInspectionsTable(inspections) {
  const body = document.getElementById("inspectionsBody");

  if (inspections.length === 0) {
    body.innerHTML = `<tr><td colspan="6">
      <div class="empty-state"><i class="bi bi-clipboard-x"></i>No inspections match these filters.</div>
    </td></tr>`;
    return;
  }

  body.innerHTML = inspections
    .map(
      (i) => `
    <tr>
      <td>${escapeHtml(i.assetName)} <span class="nameplate">${escapeHtml(i.assetTag)}</span></td>
      <td>${formatStatusLabel(i.inspectionType)}</td>
      <td><span class="${pillClass(i.overallResult)}">${formatStatusLabel(i.overallResult)}</span></td>
      <td>${escapeHtml(i.inspectorName)}</td>
      <td>${formatDate(i.inspectionDate)}</td>
      <td>${formatDate(i.nextInspectionDue)}</td>
    </tr>`
    )
    .join("");
}

// ---------------- Create form ----------------

function openInspectionForm() {
  document.getElementById("inspectionForm").reset();
  document.getElementById("checklistRows").innerHTML = "";
  checklistRowCount = 0;
  addChecklistRow();
  new bootstrap.Modal(document.getElementById("inspectionFormModal")).show();
}

function addChecklistRow() {
  checklistRowCount++;
  const rowId = `checklistRow${checklistRowCount}`;
  const html = `
    <div class="checklist-row" id="${rowId}">
      <input type="text" class="form-control form-control-sm" placeholder="e.g. Check for visible corrosion" style="flex:2" data-role="description">
      <select class="form-select form-select-sm" style="flex:0 0 110px" data-role="passed">
        <option value="true">Pass</option>
        <option value="false">Fail</option>
      </select>
      <input type="text" class="form-control form-control-sm" placeholder="Comments (optional)" style="flex:2" data-role="comments">
      <button type="button" class="btn btn-sm btn-outline-secondary" onclick="document.getElementById('${rowId}').remove()">
        <i class="bi bi-x"></i>
      </button>
    </div>`;
  document.getElementById("checklistRows").insertAdjacentHTML("beforeend", html);
}

async function submitInspectionForm() {
  const assetId = Number(document.getElementById("inspAsset").value);
  const inspectorName = document.getElementById("inspInspector").value.trim();

  if (!assetId || !inspectorName) {
    showToast("Asset and inspector name are required.", "error");
    return;
  }

  const checklistItems = Array.from(document.querySelectorAll("#checklistRows .checklist-row"))
    .map((row) => ({
      itemDescription: row.querySelector('[data-role="description"]').value.trim(),
      passed: row.querySelector('[data-role="passed"]').value === "true",
      comments: row.querySelector('[data-role="comments"]').value.trim() || null,
    }))
    .filter((item) => item.itemDescription);

  const dto = {
    assetId,
    inspectorName,
    inspectionType: document.getElementById("inspType").value,
    overallResult: document.getElementById("inspResult").value,
    nextInspectionDue: document.getElementById("inspNextDue").value || null,
    notes: document.getElementById("inspNotes").value.trim() || null,
    checklistItems,
    createWorkOrderIfNeeded: document.getElementById("inspAutoWorkOrder").checked,
  };

  try {
    await Api.createInspection(dto);
    showToast("Inspection saved.");
    bootstrap.Modal.getInstance(document.getElementById("inspectionFormModal")).hide();
    await loadInspections();
  } catch (err) {
    showToast(err.message, "error");
  }
}

function formatStatusLabel(value) {
  return String(value).replace(/([a-z])([A-Z])/g, "$1 $2");
}
