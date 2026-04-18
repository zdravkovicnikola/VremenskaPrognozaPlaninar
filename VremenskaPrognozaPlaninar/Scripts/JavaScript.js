function prikaziGrad(grad) // novi-sad
{
    var iframe1 = document.getElementById('prognoza');
    var iframe2 = document.getElementById('destinacije');

    iframe1.src = "https://www.naslovi.net/vremenska-prognoza/" + grad;

    iframe2.src = "/Home/Grad?ime=" + grad;
}