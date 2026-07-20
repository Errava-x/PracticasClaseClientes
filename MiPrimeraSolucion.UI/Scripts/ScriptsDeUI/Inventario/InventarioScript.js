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

});

