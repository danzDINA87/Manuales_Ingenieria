function toast() {
    var label = document.getElementById("txtToast").value;
    var header = document.getElementById("txtToastHeader").value;
    var icon = document.getElementById("txtToastIcon").value;

    $.toast({ heading: header, text: label, position: 'top-left', hideAfter: false, stack: false, icon: icon })
}