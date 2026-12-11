// JavaScript source code

// --- Função para Copiar o Cupom de Desconto ---
function copiarCupom() {
    const textoCupom = document.getElementById('textoCupom').innerText;

    // Copia o texto para a área de transferência do usuário
    navigator.clipboard.writeText(textoCupom).then(() => {

        // Exibe um alerta flutuante elegante (SweetAlert2)
        Swal.fire({
            title: 'Cupom Copiado',
            text: `O código "${textoCupom}" foi copiado para a área de transferência.`,
            icon: 'success',
            toast: true,
            position: 'top-end',
            showConfirmButton: false,
            timer: 3000,
            timerProgressBar: true
        });
    });
}

// 1. Base de Dados de Produtos (Simulação de API)
const produtos = [
    {
        id: 1,
        nome: "Teclado Mecânico RGB",
        categoria: "perifericos",
        descricao: "Switches azuis de alta qualidade e iluminação customizável.",
        preco: 189.00,
        precoAntigo: 250.00,
        imagem: "https://picsum.photos/id/1/300/200"
    },
    {
        id: 2,
        nome: "Mouse Gamer 16000 DPI",
        categoria: "perifericos",
        descricao: "Sensor óptico de alta precisão e 6 botões programáveis.",
        preco: 139.00,
        precoAntigo: 190.00,
        imagem: "https://picsum.photos/id/2/300/200"
    },
    {
        id: 3,
        nome: "Headeset Surround 7.1",
        categoria: "perifericos",
        descricao: "Microfone com cancelamento de ruído e espumas super macias.",
        preco: 299.00,
        precoAntigo: 380.00,
        imagem: "https://picsum.photos/id/3/300/200"
    },
    {
        id: 4,
        nome: "Monitor 144Hz 1ms Full HD",
        categoria: "monitored",
        descricao: "Painel IPS com suporte a FreeSync e bordas ultrafinas.",
        preco: 899.00,
        precoAntigo: 1200.00,
        imagem: "https://picsum.photos/id/4/300/200"
    },
];
// 2. Estrutura e Lógica do Carrinho com LOCALSTORAGE
// Carrega os dados salvos no navegador ou inicia com um array vazio
let carrinho = JSON.parse(localStorage.getItem('carrinho')) || [];

// Função responsável por salvar as alterações do carrinho no localStorage
function salvarCarrinho() {
    localStorage.setItem('carrinho', JSON.stringify(carrinho));
}

// 2. Função para Renderizar os Produtos na Tela
function renderizarProdutos(lista = produtos) {
    
    const container = document.getElementById('listaProdutos');

    // 2. Checa se o elemento existe no HTML
    if (!container) return;

    container.innerHTML = ''; // 3. Limpa o conteúdo antigo

    // 4. Percorre a lista e adiciona cada card
    lista.forEach(produto => {
        const col = document.createElement('div');
        col.className = 'col-lg-3 col-md-4 col-sm-6';


        col.innerHTML = `
            <div class="card card-produto h-100 border shadow-sm rounded-4 overflow-hidden">
                <div class="img-container bg-light text-center p-2 position-relative">
                    <img src="${produto.imagem}" class="card-img-top img-fluid rounded-3" alt="${produto.nome}">
                    <button onclick="abrirQuickView(${produto.id})" class="btn btn-sm btn-light rounded-pill position-absolute top-0 end-0 m-3 shadow-sm" title="Espiadinha Rápida">
                        <i class="fa-solid fa-eye text-primary"></i>
                    </button>
                </div>
                <div class="card-body d-flex flex-column">
                    <span class="badge bg-light text-secondary mb-2 align-self-start border text-capitalize">${produto.categoria}</span>
                    <h5 class="card-title fw-bold fs-6">${produto.nome}</h5>
                    <p class="card-text text-muted small flex-grow-1">${produto.descricao}</p>
                    <div class="d-flex justify-content-between align-items-center mt-3">
                        <div>
                            <small class="text-decoration-line-through text-muted d-block">R$ ${produto.precoAntigo.toFixed(2).replace('.', ',')}</small>
                            <span class="fs-5 fw-bold text-primary">R$ ${produto.preco.toFixed(2).replace('.', ',')}</span>
                        </div>
                        <button onclick="adicionarAoCarrinho(${produto.id})" class="btn btn-primary btn-add-cart rounded-circle p-2 d-flex align-items-center justify-content-center" style="width: 42px; height: 42px;">
                            <i class="fa-solid fa-cart-plus"></i>
                        </button>
                    </div>
                </div>
            </div>
        `;
        container.appendChild(col);
    });
}

// Função para filtrar os produtos por categoria
function filtrarCategoria(categoriaSelecionada) {
    if (categoriaSelecionada === 'todos') {
        renderizarProdutos(produtos);
    } else {
        const produtosFiltrados = produtos.filter(prodouto => produto.categoria === categoriaSelecionada);
        renderizarProdutos(produtosFiltrados);
    }
}

// Inicializa os produtos ao carregar a página
document.addEventListener('DOMContentLoaded', () => {
    renderizarProdutos(produtos);
});


function adicionarAoCarrinho(idProdutos) {
    // Procura o produto na base pelo ID
    const produtoEncontrado = produtos.find(p => p.id === idProdutos);
    if (!produtoEncontrado) return;

    // Verifica se já está no carrinho
    const itemNoCarrinho = carrinho.find(item => item.id === idProdutos);

    if (itemNoCarrinho) {
        itemNoCarrinho.quantidade += 1;
    } else {
        carrinho.push({
            ...produtoEncontrado,
            quantidade: 1
        });
    }
    salvarCarrinho();
    atualizarContadorCarrinho();
    renderizarCarrinho(); // <--- Adicione esta linha para atualizar a lista na hora!

    // Notificação rápida visual
    //alert(`${produtoEncontrado.nome} adicionado ao carrinho`);
    Swal.fire({
        toast: true,
        position: 'top-end',
        icon: 'success',
        title: `${produtoEncontrado.nome} adicionado ao carrinho`,
        showConfirmButton: false,
        timer: 2000,
        timerProgressBar: true
    });
}

// Atualiza o número no ícone do carrinho na Navbar
function atualizarContadorCarrinho() {
    const contador = document.getElementById('carrinhoQuantidade'); // Certifique-se de ter este ID na tag do número no HTML
    if (!contador) return;

    const totalItens = carrinho.reduce((acc, item) => acc + item.quantidade, 0);
    contador.innerText = totalItens;
}

// Função para carregar os dados do produto dentro do Modal de Espiadinha Rápida
function abrirQuickView(idProdutos) {
    // 1. Localiza o produto no array 'produtos' usando o ID
    const produto = produtos.find(p => p.id === idProdutos);
    if (!produto) return;

    // 2. Preenche os elementos do Modal com os dados do produto
    document.getElementById('quickViewImage').src = produto.imagem;
    document.getElementById('quickViewTitle').innerText = produto.nome;
    //document.getElementById('quickViewCategory').innerText = produto.categoria;
    document.getElementById('quickViewDescription').innerText = produto.descricao;
    document.getElementById('quickViewPrice').innerText = `R$ ${produto.preco.toFixed(2).replace('.', '.')}`;
    document.getElementById('quickViewOldPrice').innerText = ` R$ ${produto.precoAntigo.toFixed(2).replace('.', '.')}`;

    // 3. Exibe o Modal do Bootstrap via JavaScript
    const modalElement = document.getElementById('modalQuickView');
    const modal = new bootstrap.Modal(modalElement);
    modal.show();
}


// Função para desenhar os itens dentro do Offcanvas/Modal do Carrinho
function renderizarCarrinho() {
    const container = document.getElementById('listaCarrinho');
    const totalElemento = document.getElementById('carrinhoTotal');

    if (!container) return;

    // Se o carrinho estiver vazio
    if (carrinho.length === 0) {
        container.innerHTML = `<p class="text-center text-muted my-4">Seu carrinho está vazio.</p>`;
        if (totalElemento) totalElemento.innerText = 'R$ 0,00';
        return;
    }

    container.innerHTML = '';
    let totalGeral = 0;

    carrinho.forEach(item => {
        const subtotal = item.preco * item.quantidade;
        totalGeral += subtotal;

        const itemDiv = document.createElement('div');
        itemDiv.className = 'd-flex align-items-center justify-content-between border-bottom pb-2 mb-2';

        itemDiv.innerHTML = `
            <div class="d-flex align-items-center gap-2">
                <img src="${item.imagem}" alt="${item.nome}" style="width: 50px; height: 50px; object-fit: cover;" class="rounded">
                <div>
                    <h6 class="mb-0 fs-6 fw-bold">${item.nome}</h6>
                    <small class="text-muted">R$ ${item.preco.toFixed(2).replace('.', ',')} x ${item.quantidade}</small>
                </div>
            </div>
            <div class="d-flex align-items-center gap-2">
                <span class="fw-bold text-primary">R$ ${subtotal.toFixed(2).replace('.', ',')}</span>
                <button onclick="removerDoCarrinho(${item.id})" class="btn btn-sm btn-outline-danger border-0">
                    <i class="fa-solid fa-trash"></i>
                </button>
            </div>
        `;

        container.appendChild(itemDiv);
    });

    if (totalElemento) {
        totalElemento.innerText = `R$ ${totalGeral.toFixed(2).replace('.', ',')}`;
    }
}

// Função para remover um produto do carrinho
function removerDoCarrinho(idProduto) {
    carrinho = carrinho.filter(item => item.id !== idProduto);
    atualizarContadorCarrinho();
    renderizarCarrinho();
}


// Função para finalizar a compra utilizando SweetAlert2
function finalizarCompra() {
    // 1. Validação de carrinho vazio
    if (carrinho.length === 0) {
        Swal.fire({
            icon: 'warning',
            title: 'Carrinho Vazio',
            text: 'Adicione produtos antes de finalizar a compra.',
            showConfirmButton: '#0d6efd'
        });
        return;
    }

    // 2. Cálculo do valor total
    const totalGeral = carrinho.reduce((acc, item) => acc + (item.preco * item.quantidade), 0);
    const totalFormatado = `R$ ${totalGeral.toFixed(2).replace('.', ',')}`;

    // 3. Alerta estilizado de sucesso
    Swal.fire({
        icon: 'success',
        title: 'Pedido Confirmado! 🎉',
        html: `Sua compra no valor de <b>${totalFormatado}</b> foi realizado com sucesso!`,
        ConfirmButtonText: 'Excelente!',
        confirmButtonColor: '#198754'
    }).then(() => {
        // 4. Limpeza do carrinho após fechar o alerta
        salvarCarrinho();
        atualizarContadorCarrinho();
        renderizarCarrinho();

        // 5. Fechamento do Offcanvas
        const offcanvasElement = document.getElementById('carrinhoOffcanavas');
        const instance = bootstrap.Offcanvas.getInstance(offcanvasElement);
        if (instance) {
            instance.hide();
        }
    });

}


document.addEventListener('DOMContentLoaded', () => {
    renderizarProdutos(produtos);
    renderizarCarrinho();
    atualizarContadorCarrinho();
});


             ///ESSA PARTE É A PARTE DA NOSSA REQUISIÇÃO COM A API
// 1. Remove a borda vermelha assim que o usuário começa a digitar em qualquer camp

///LOGIN E SENHA
$('#loginEmail, #loginSenha').on('input', function () {
    $(this).removeClass('campo-erro is-invalid');
});

// 2. Envio do formulário de login
$('#formLogin').on('submit', function (e) {
    e.preventDefault();

    // 1. Captura o botão de envio
    const $btn = $(this).find('button[type="submit"]');

    // 2. Guarda o texto original do botão para restaurar depois
    const textoOriginal = $btn.html();

    // 3. ATIVA O LOADING: Desabilita e adiciona o spinner
    $btn.prop('disabled', true).html(`
        <span class="spinner-border spinner-border-sm me-2" role="status" aria-hidden="true"></span>
        Carregando...
    `);

    const $email = $('#loginEmail');
    const $senha = $('#loginSenha');
    const emailVal = $email.val().trim();
    const senhaVal = $senha.val().trim();

    let temErro = false;

    // Reseta validações anteriores
    $email.removeClass('campo-erro is-invalid');
    $senha.removeClass('campo-erro is-invalid');

    // Validação do e-mail
    if (!emailVal) {
        $email.addClass('campo-erro is-invalid');
        temErro = true;
    }

    // Validação da senha
    if (!senhaVal) {
        $senha.addClass('campo-erro is-invalid');
        temErro = true;
    }

    // Se houver campos vazios, exibe o SweetAlert2
    if (temErro) {
        Swal.fire({
            icon: 'warning',
            title: 'Atenção!',
            text: 'Por favor, preencha todos os campos destacados em vermelho.',
            confirmButtonColor: '#0d6efd'
        });
        return;
    }

    // Se passou na validação, faz a requisição AJAX via jQuery
    $.ajax({
        url: 'https://localhost:44301/api/Auth/login',
        type: 'POST',
        contentType: 'application/json',
        data: JSON.stringify({
            email: $email.val().trim(),
            senha: $senha.val().trim()
        }),
        success: function (resposta) {

            // 1. Pega o nome que veio da resposta da sua API (ou usa 'Cliente' se não vier nome)
            const nomeUsuario = resposta.nome || resposta.usuario || 'Cliente';

            // 2. Salva o nome na memória do navegador (localStorage)
            localStorage.setItem('usuarioNome', resposta.usuario.email);

            // 3. Chama a função que esconde o 'Entrar' e mostra o Perfil na Navbar
            atualizarInterfaceUsuario();

            // 4. Mostra a mensagem de sucesso com o SweetAlert2
            Swal.fire({
                icon: 'success',
                title: 'Bem-vindo!',
                text: 'Login realizado com sucesso.',
                timer: 2000,
                showConfirmButton: false
            });
            // 5. Fecha a janela modal de login
            $('#authModal').modal('hide');

        },
        error: function (xhr) {
            $email.addClass('is-invalid campo-erro');
            $senha.addClass('is-invalid campo-erro');

            Swal.fire({
                icon: 'error',
                title: 'Erro de Autenticação',
                text: 'E-mail ou senha incorretos.',
                confirmButtonColor: '#dc3545'
            });
        },
        complete: function () {
            $btn.prop('disabled', false).html(textoOriginal);
        }
    });
});

// Ação do botão "Sair" (Logout)
$(document).on('click', '#btnLogout', function () {
    //Remove o registro de login do navegador
    localStorage.removeItem('usuarioNome');

    // Atualiza a barra superior (volta o botão Entrar)
    atualizarInterfaceUsuario();

    // Alerta visual de saída
    Swal.fire({
        icon: 'info',
        title: 'Sessão encerrada',
        text: 'Você saiu da sua conta.',
        timer: 1500,
        showConfirmButton: false
    });
});


//ESSA PARTE SERVE PARA FAZER CADASTRO DE NOVOS CLIENTES

// Remove destaque de erro ao digitar
$('#cadNome, #cadEmail, #cadCpf, #cadTelefone, #cadSenha').on('input', function () {
    $(this).removeClass('is-invalid');
});

// Envio do formulário de cadastro
$('#formCadastro').on('submit', function (e) {
    const form = this;
    const $nome = $('#cadNome');
    const $email = $('#cadEmail');
    const $cpf = $('#cadCpf');
    const $telefone = $('#cadTelefone');
    const $senha = $('#cadSenha');

    // Validação nativa do HTML5
    if (!form.checkValidity()) {
        e.preventDefault();
        e.stopPropagation();

        if (!$onme[0].checkValidity()) $ome.addClass('is-invalid');
        if (!$email[0].checkValidity()) $email.addClass('is-invalid');
        if (!$cpf[0].checkValidity()) $cpf.addClass('is-invalid');
        if (!$telefone[0].checkValidity) $telfone.addClass('is-invalid');
        if (!$senha[0].checkValidity) $senha.addClass('is-invalid');

        Swal.fire({
            icon: 'warning',
            title: 'Atenção',
            text: 'Preencha todos os campos do cadastro corretamente.',
            confirmButtonColor: '#0d6efd'
        });
        return;
    }
    e.preventDefault();

    // Requisição enviando o objeto idêntico ao Swagger
    $.ajax({
        url: 'https://localhost:44301/api/Auth/registrar',
        type: 'POST',
        contentType: 'application/json',
        data: JSON.stringify({
            nome: $nome.val().trim(),
            email: $email.val().trim(),
            cpf: $cpf.val().trim(),
            telefone: $telefone.val().trim(),
            senha: $senha.val().trim()
        }),
        success: function (resposta) {
            Swal.fire({
                icon: 'success',
                title: 'Conta Criada!',
                text: 'Cadastro realizado com sucesso. Agora você pode fazer login.',
                confirmButtonColor: '#0d6efd'
            });
            form.reset();
        },
        error: function (xhr) {
            $email.addClass('is-invalid');

            Swal.fire({
                icon: 'error',
                title: 'Erro no Cadastro',
                text: 'Não foi possível cadastrar. Verifique os dados inseridos.',
                confirmButtonColor: 'dc3545'
            });
        }
    });
});

// Função que checa o estado do login e ajusta a Navbar
function atualizarInterfaceUsuario() {
    // Pega o nome do usuário salvo na memória do navegador
    const usuarioLogado = localStorage.getItem('usuarioNome');

   // console.log('Verificando login no localStorage:', usuarioLogado);

    if (usuarioLogado) {

        // Se estiver logado: esconde o botão "Entrar" e mostra o Perfil
        $('#menuDeslogado').addClass('d-none');
        $('#menuLogado').removeClass('d-none');
        $('#nomeUsuarioHeader').text(usuarioLogado);
    } else {
        // Se estiver deslogado: mostra o botão "Entrar" e esconde o Perfil
        $('#menuDeslogado').removeClass('d-none');
        $('#menuLogado').addClass('d-none');
    }
}


//FUNÇÃO DO GET CARRINHO
// --- PARTE 2: Gestão do Carrinho (API) ---
function carregarCarrinho() {
    $.ajax({
        url: 'https://localhost:44301/api/Carrinho',
        type: 'GET',
        dataType: 'json',
        success: function (resposta) {
            //console.log('Dados do carrinho:', resposta);

            // Acessa a lista interna 'itens' que vimos no Swagger
            const listaDeProdutos = resposta.itens;



            console.log('--- TESTE CARRINHO ---');
            console.log('Resposta completa da API:', resposta);
            console.log('Quantidade de itens:', resposta.itens.length);
            // Atualiza a bolinha vermelha com a quantidade total
            $('#contadorCarrinho').text(listaDeProdutos.length);
        },
        error: function (erro) {
            console.error('Erro ao buscar o carrinho:', erro);
        }
    });
}


// --- PARTE 3: Execução ao Carregar a Página ---
$(document).ready(function () {
    // 1. Atualiza a interface do perfil
    atualizarInterfaceUsuario();

    // 2. Busca os dados do carrinho na API
    carregarCarrinho();

});


////MÉTODO POST ADICIONAR AO CARRINHO
function adicionarAoCarrinho(idProduto, quantidade) {
    const dadosEnvio = JSON.stringify({
        id: idProduto,
        quantidade: quantidade
    });

    $.ajax({
        url: 'https://localhost:44301/api/Carrinho/adicionar',
        type: 'POST',
        contentType: 'application/json',
        data: dadosEnvio,
        success: function (resposta) {
            console.log('Sucesso:', resposta.mensagem);

            // CONEXÃO COM O GET: Atualiza o contador na hora
            carregarCarrinho();
        },
        error: function (erro) {
            console.error('Erro ao adicionar item:', erro);
        }
    });
}