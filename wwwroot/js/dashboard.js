document.addEventListener("DOMContentLoaded", function () {
  async function loadTopProducts() {
    try {
      const resp = await fetch("/Dashboard/TopProductsData");
      if (!resp.ok) return;
      const json = await resp.json();
      const labels = json.labels;
      const data = json.data;

      const ctx = document.getElementById("topProductsChart").getContext("2d");
      // paleta armónica (Blues - ColorBrewer) para evitar aspecto arcoíris
      const palette = [
        "#08306b",
        "#08519c",
        "#2171b5",
        "#4292c6",
        "#6baed6",
        "#9ecae1",
        "#c6dbef",
        "#deebf7",
        "#eff6ff",
        "#eaf4fb",
      ];
      const backgroundColors = labels.map((_, i) => {
        // ligera variación de opacidad
        return palette[i % palette.length];
      });

      new Chart(ctx, {
        type: "bar",
        data: {
          labels: labels,
          datasets: [
            {
              label: "Unidades vendidas",
              data: data,
              backgroundColor: backgroundColors,
              borderRadius: 6,
              barPercentage: 0.7,
            },
          ],
        },
        options: {
          responsive: true,
          plugins: {
            legend: { display: false },
            tooltip: {
              callbacks: {
                label: function (ctx) {
                  return ctx.dataset.label + ": " + ctx.parsed.y;
                },
              },
            },
          },
          scales: {
            x: {
              ticks: { maxRotation: 45, minRotation: 0 },
              grid: { display: false },
            },
            y: { beginAtZero: true, grid: { color: "#eee" } },
          },
        },
      });
    } catch (err) {
      console.error("Error loading top products", err);
    }
  }

  loadTopProducts();
});
