let table = new DataTable('#myTable');

$(document).ready(function () {
	$('#mostrarAlerta').click(function () {
		alert('Hola mundo');
	});
});

$(document).ready(function () {

	$('#mostrarAlerta').click(function () {
		//alert('Hola mundo');
		Swal.fire({
			title: "Hola mundo",
			icon: "success",
			draggable: true
		});
	});

	$('#mostrarVistaParcial').click(function () {
		$.ajax({
			url: '/Inventario/ObtenerMiVistaParcial',
			data: { id: 2 },
			type: 'GET',
			success: function (response) {
				$('#exampleModal .modal-body').html(response);
				$('#exampleModal').modal('show');
			},
			error: function (xhr, status, error) {
				console.error('Error al obtener la vista parcial:', error);
				Swal.fire({
					title: "Ocurrió un error inesperado",
					icon: "error",
					draggable: true
				});
			}
		});
});

});