// CUSTOM PILL RADIO SELECT

$('.pill-group').click(function() {
	$('.custom-pill-radio').removeClass(function(index, className) {
		return (className.match (/(^|\s)select-\S+/g) || []).join(' ');
	});
	$('.custom-pill-radio').addClass('select-' + $(this).attr('data-class'));
});