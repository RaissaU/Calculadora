const tela = document.getElementById('tela');
const botoes = document.querySelector('.botoes');

let expressao = '';

botoes.addEventListener('click', (evento) => {
    const valor = evento.target.innerText;

    if (valor === 'C') {
        expressao = '';
        tela.value = '';
    } else if (valor === '=') {
        try {
            // A função `eval()` é perigosa em produção, mas para um projeto simples é OK.
            // Ela executa a string como um código JavaScript.
            tela.value = eval(expressao);
            expressao = tela.value;
        } catch (e) {
            tela.value = 'Erro';
            expressao = '';
        }
    } else {
        expressao += valor;
        tela.value = expressao;
    }
});