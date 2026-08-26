// ==========================================================================
// assets.js - drives the Assets page: list, filters, create/edit, detail view
// ==========================================================================

let categories = [];
let locations = [];
let allAssets = [];

document.addEventListener("DOMContentLoaded", init);

async function init() {
  try {
    [categories, locations] = await Promise.all([Api.getCategories(), Api.getLocations()]);
    populateLookupSelects();
    await loadAssets();

    document.getElementById("filterSearch").addEventListener("input", debounce(loadAssets, 300));
    document.getElementById("filterCategory").addEventListener("change", loadAssets);
    document.getElementById("filterLocation").addEventListener("change", loadAssets);
    document.getElementById("filterStatus").addEventListener("change", loadAssets);
  } catch (err) {
    showToast(`Failed to initialize page: ${err.message}`, "error");
  }
}

function populateLookupSelects() {
  const catOptions = categories.map((c) => `<option value="${c.categoryId}">${escapeHtml(c.name)}</option>`).join("");
  const locOptions = locations.map((l) => `<option value="${l.locationId}">${escapeHtml(l.name)}</option>`).join("");

  document.getElementById("filterCategory").insertAdjacentHTML("beforeend", catOptions);
  document.getElementById("filterLocation").insertAdjacentHTML("beforeend", locOptions);
  document.getElementById("assetCategory").innerHTML = catOptions;
  document.getElementById("assetLocation").innerHTML = locOptions;
}

async function loadAssets() {
  const filters = {
    search: document.getElementById("filterSearch").value.trim(),
    categoryId: document.getElementById("filterCategory").value,
    locationId: document.getElementById("filterLocation").value,
    status: document.getElementById("filterStatus").value,
  };

  try {
    allAssets = await Api.getAssets(filters);
    renderAssetsTable(allAssets);
  } catch (err) {
    showToast(`Could not load assets: ${err.message}`, "error");
  }
}

function renderAssetsTable(assets) {
  const body = document.getElementById("assetsBody");

  if (assets.length === 0) {
    body.innerHTML = `<tr><td colspan="8">
      <div class="empty-state"><i class="bi bi-inboxes"></i>No assets match these filters.</div>
    </td></tr>`;
    return;
  }

  body.innerHTML = assets
    .map(
      (a) => `
    <tr style="cursor:pointer" onclick="openAssetDetail(${a.assetId})">
      <td><span class="nameplate">${escapeHtml(a.assetTag)}</span></td>
      <td>${escapeHtml(a.name)}</td>
      <td>${escapeHtml(a.categoryName)}</td>
      <td>${escapeHtml(a.locationName)}</td>
      <td><span class="${pillClass(a.status)}">${formatStatusLabel(a.status)}</span></td>
      <td class="numeric">${a.openWorkOrderCount}</td>
      <td>${formatDate(a.lastInspectionDate)}</td>
      <td class="text-end">
        <button class="btn btn-sm btn-outline-secondary" onclick="event.stopPropagation(); openEditAssetForm(${a.assetId})">
          <i class="bi bi-pencil"></i>
        </button>
      </td>
    </tr>`
    )
    .join("");
}

// ---------------- Create / Edit form ----------------

function openCreateAssetForm() {
  document.getElementById("assetFormTitle").textContent = "Add Asset";
  document.getElementById("assetForm").reset();
  document.getElementById("assetId").value = "";
  document.getElementById("statusFieldWrapper").style.display = "none";
}

function openEditAssetForm(id) {
  const asset = allAssets.find((a) => a.assetId === id);
  if (!asset) return;

  document.getElementById("assetFormTitle").textContent = `Edit Asset — ${asset.assetTag}`;
  document.getElementById("assetId").value = asset.assetId;
  document.getElementById("assetTag").value = asset.assetTag;
  document.getElementById("assetName").value = asset.name;
  document.getElementById("assetCategory").value = asset.categoryId;
  document.getElementById("assetLocation").value = asset.locationId;
  document.getElementById("assetManufacturer").value = asset.manufacturer || "";
  document.getElementById("assetModel").value = asset.model || "";
  document.getElementById("assetSerial").value = asset.serialNumber || "";
  document.getElementById("assetLifeYears").value = asset.expectedLifeYears || "";
  document.getElementById("assetPurchaseDate").value = asset.purchaseDate || "";
  document.getElementById("assetPurchaseCost").value = asset.purchaseCost || "";
  document.getElementById("assetWarranty").value = asset.warrantyExpiryDate || "";
  document.getElementById("assetNotes").value = asset.notes || "";

  document.getElementById("statusFieldWrapper").style.display = "block";
  document.getElementById("assetStatus").value = asset.status;

  new bootstrap.Modal(document.getElementById("assetFormModal")).show();
}

async function submitAssetForm() {
  const id = document.getElementById("assetId").value;

  const dto = {
    assetTag: document.getElementById("assetTag").value.trim(),
    name: document.getElementById("assetName").value.trim(),
    categoryId: Number(document.getElementById("assetCategory").value),
    locationId: Number(document.getElementById("assetLocation").value),
    manufacturer: document.getElementById("assetManufacturer").value.trim() || null,
    model: document.getElementById("assetModel").value.trim() || null,
    serialNumber: document.getElementById("assetSerial").value.trim() || null,
    expectedLifeYears: document.getElementById("assetLifeYears").value || null,
    purchaseDate: document.getElementById("assetPurchaseDate").value || null,
    purchaseCost: document.getElementById("assetPurchaseCost").value || null,
    warrantyExpiryDate: document.getElementById("assetWarranty").value || null,
    notes: document.getElementById("assetNotes").value.trim() || null,
  };

  if (!dto.assetTag || !dto.name || !dto.categoryId || !dto.locationId) {
    showToast("Asset tag, name, category, and location are required.", "error");
    return;
  }

  try {
    if (id) {
      dto.status = document.getElementById("assetStatus").value;
      await Api.updateAsset(id, dto);
      showToast(`${dto.assetTag} updated.`);
    } else {
      await Api.createAsset(dto);
      showToast(`${dto.assetTag} added.`);
    }
    bootstrap.Modal.getInstance(document.getElementById("assetFormModal")).hide();
    await loadAssets();
  } catch (err) {
    showToast(err.message, "error");
  }
}

// ---------------- Detail view ----------------

async function openAssetDetail(id) {
  const modalEl = document.getElementById("assetDetailModal");
  const modal = new bootstrap.Modal(modalEl);
  document.getElementById("detailAssetBody").innerHTML = `<div class="text-center text-secondary py-4">Loading…</div>`;
  modal.show();

  try {
    const [asset, inspections, workOrders] = await Promise.all([
      Api.getAsset(id),
      Api.getInspections({ assetId: id }),
      Api.getWorkOrders({ assetId: id }),
    ]);

    document.getElementById("detailAssetTitle").innerHTML =
      `${escapeHtml(asset.name)} <span class="nameplate ms-2">${escapeHtml(asset.assetTag)}</span>`;

    document.getElementById("detailAssetBody").innerHTML = renderAssetDetail(asset, inspections, workOrders);
  } catch (err) {
    document.getElementById("detailAssetBody").innerHTML =
      `<div class="empty-state"><i class="bi bi-exclamation-triangle"></i>Could not load asset: ${escapeHtml(err.message)}</div>`;
  }
}

function renderAssetDetail(asset, inspections, workOrders) {
  const infoRows = [
    ["Category", asset.categoryName],
    ["Location", asset.locationName],
    ["Status", `<span class="${pillClass(asset.status)}">${formatStatusLabel(asset.status)}</span>`],
    ["Manufacturer / Model", `${asset.manufacturer || "—"} / ${asset.model || "—"}`],
    ["Serial Number", asset.serialNumber || "—"],
    ["Purchase Date / Cost", `${formatDate(asset.purchaseDate)} · ${formatCurrency(asset.purchaseCost)}`],
    ["Warranty Expiry", formatDate(asset.warrantyExpiryDate)],
    ["Expected Life", asset.expectedLifeYears ? `${asset.expectedLifeYears} years` : "—"],
    ["Notes", asset.notes || "—"],
  ];

  const infoHtml = infoRows
    .map(([label, value]) => `<div class="row mb-1"><div class="col-5 text-secondary small">${label}</div><div class="col-7">${value}</div></div>`)
    .join("");

  const inspRows = inspections.length
    ? inspections
        .slice(0, 5)
        .map(
          (i) => `<tr>
            <td>${formatDate(i.inspectionDate)}</td>
            <td>${escapeHtml(i.inspectorName)}</td>
            <td><span class="${pillClass(i.overallResult)}">${formatStatusLabel(i.overallResult)}</span></td>
          </tr>`
        )
        .join("")
    : `<tr><td colspan="3" class="text-center text-secondary py-3">No inspections recorded.</td></tr>`;

  const woRows = workOrders.length
    ? workOrders
        .slice(0, 5)
        .map(
          (w) => `<tr>
            <td><span class="nameplate">${escapeHtml(w.workOrderNumber)}</span></td>
            <td>${escapeHtml(w.title)}</td>
            <td><span class="${pillClass(w.status)}">${formatStatusLabel(w.status)}</span></td>
          </tr>`
        )
        .join("")
    : `<tr><td colspan="3" class="text-center text-secondary py-3">No work orders recorded.</td></tr>`;

  return `
    <h6 class="text-uppercase small fw-bold text-secondary mb-2">Details</h6>
    ${infoHtml}

    <h6 class="text-uppercase small fw-bold text-secondary mt-4 mb-2">Recent Inspections</h6>
    <table class="data-table"><tbody>${inspRows}</tbody></table>

    <h6 class="text-uppercase small fw-bold text-secondary mt-4 mb-2">Recent Work Orders</h6>
    <table class="data-table"><tbody>${woRows}</tbody></table>
  `;
}

// ---------------- Helpers ----------------

function formatStatusLabel(value) {
  return String(value).replace(/([a-z])([A-Z])/g, "$1 $2");
}

function debounce(fn, wait) {
  let t;
  return (...args) => {
    clearTimeout(t);
    t = setTimeout(() => fn(...args), wait);
  };
}
