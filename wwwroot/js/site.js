const toggle = document.querySelector('.toggle');
const menu = document.querySelector('.menu');

toggle.addEventListener('click', () => {
    console.log("click");
    menu.classList.toggle('activo');
});