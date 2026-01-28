document.addEventListener('DOMContentLoaded', () => {

const btnAbrir = document.getElementById('btn-abrir');
const modal = document.getElementById('modal-form');
const btnCancel = document.getElementById('btn-cancel');


btnAbrir.addEventListener('click', () => {
     modal.classList.add('open'); 
});

btnCancel.addEventListener('click', () => {
     modal.classList.remove('open');
});

});


