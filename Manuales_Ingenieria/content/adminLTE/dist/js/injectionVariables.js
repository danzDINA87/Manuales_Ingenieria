
function CleanInjectionVariables(evt) {

    //asignamos el valor de la tecla a keynum
    if (window.event) {// IE
        keynum = evt.keyCode;
    } else {
        keynum = evt.which;
    }
    //valida el '
    if (keynum == 39) {
        return false;
    }
    else if (keynum > 47 && keynum < 58) {
        return true;
    }
    //mayusculas
    else if (keynum > 64 && keynum < 91) {
        return true;
    }
    //minusculas
    else if (keynum > 96 && keynum < 123) {
        return true;
    }
    //Ñ o ñ
    else if (keynum == 164 || keynum == 165 || keynum == 209 || keynum == 241) {
        return true;
    }
    //Espacio
    else if (keynum == 32) {
        return true;
    }

}