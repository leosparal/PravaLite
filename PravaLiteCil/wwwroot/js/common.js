$(function () {
	$(document).on("click", function () {
		$('.ui-tooltip').remove();
	});
	$(document).on("keypress", function () {
		$('.ui-tooltip').remove();
	});
	$('table').on("mouseout", function () {
		$('.ui-tooltip').remove();
	});
});