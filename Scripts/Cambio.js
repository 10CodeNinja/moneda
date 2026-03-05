$(document).ready(function () {
    console.log("listo");
})
const unaListaParaAlmacenar = []
function Convertir() {
    var entrada = document.getElementById("seleccionEntrada").value;
    var salida = document.getElementById("seleccionSalida").value;
    var cantidadDinero = document.getElementById("monedaInput").value;

    if (cantidadDinero < 0) {
        alert("La cantidad no puede ser 0");
        return;
    }
    console.log(entrada)
    console.log(salida)
    console.log(cantidadDinero)

  
    const informacion = {
        cantidad : cantidadDinero,
        tipoMonedaEntrada : entrada,
        tipoMonedaSalida : salida
    }

    console.log(informacion)

    $.ajax({
        url: '/Moneda/ConvertirMoneda',
        type: 'GET',
        data: {
            informacion
        }, success: function (e) {
            if (e.success) {

                $("#resultado").val(e.cambio.rates.CAD);
                $("#tazaResultado").val(e.cambio.rates.CAD);
                $("#fecha").val(e.cambio.rates.CAD);
                GuardarHistorial(e.cambio.amount, e.cambio.date, e.cambio.rates.CAD);

            } else {
                console.log(e.message)
            }
        }, error: function (e) {

        }
    })
}

function GuardarHistorial(amount, date, result) {
    const guardarValor = {
        cantidad: amount,
        fecha : date,
        resultado : result
    }
    unaListaParaAlmacenar.push(guardarValor)

    localStorage.setItem('historial', JSON.stringify(unaListaParaAlmacenar));

    const tbody = $("#tbody");
    $.each(unaListaParaAlmacenar, function () {
        let fila = `
        <tr>
        <td>${unaListaParaAlmacenar.cantidad}</td>
        <td>${unaListaParaAlmacenar.fecha}</td>
        <td>${unaListaParaAlmacenar.resultado}</td>
        </tr>
        `

        tbody.append(fila);
    })
}