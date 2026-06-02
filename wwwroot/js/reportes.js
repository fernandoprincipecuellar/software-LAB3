document.addEventListener("DOMContentLoaded", function () {
  const form = document.getElementById("filterForm");
  const modeDay = document.getElementById("modeDay");
  const modeMonth = document.getElementById("modeMonth");
  const dayPicker = document.getElementById("dayPicker");
  const monthPicker = document.getElementById("monthPicker");
  const singleDate = document.getElementById("singleDate");
  const singleMonth = document.getElementById("singleMonth");

  function pad(n) {
    return n < 10 ? "0" + n : "" + n;
  }

  // init defaults
  const today = new Date();
  singleDate.value = today.toISOString().slice(0, 10);
  singleMonth.value = today.getFullYear() + "-" + pad(today.getMonth() + 1);

  function togglePickers() {
    if (modeDay.checked) {
      dayPicker.classList.remove("d-none");
      monthPicker.classList.add("d-none");
    } else {
      dayPicker.classList.add("d-none");
      monthPicker.classList.remove("d-none");
    }
  }

  modeDay.addEventListener("change", togglePickers);
  modeMonth.addEventListener("change", togglePickers);
  togglePickers();

  form.addEventListener("submit", async function (e) {
    e.preventDefault();

    let start, end;
    if (modeDay.checked) {
      const d = singleDate.value; // yyyy-mm-dd
      start = d;
      end = d;
    } else {
      const m = singleMonth.value; // yyyy-mm
      if (!m) {
        alert("Seleccione un mes");
        return;
      }
      const parts = m.split("-");
      const y = parseInt(parts[0], 10);
      const mm = parseInt(parts[1], 10);
      const lastDay = new Date(y, mm, 0).getDate();
      start = `${y}-${pad(mm)}-01`;
      end = `${y}-${pad(mm)}-${pad(lastDay)}`;
    }

    const body = new FormData();
    body.append("fechaInicio", start);
    body.append("fechaFin", end);

    // use explicit URL to avoid posting to the current page (which could return full Index)
    const url = "/Reportes/Filtrar";
    document.getElementById("reportResults").innerHTML = ""; // clear while loading
    const resp = await fetch(url, { method: "POST", body: body });
    if (resp.ok) {
      const html = await resp.text();
      document.getElementById("reportResults").innerHTML = html;
    } else {
      alert("Error al consultar reportes");
    }
  });

  // submit once on load to render default report
  setTimeout(
    () =>
      form.requestSubmit?.() ??
      form.dispatchEvent(new Event("submit", { cancelable: true })),
    150,
  );
});
