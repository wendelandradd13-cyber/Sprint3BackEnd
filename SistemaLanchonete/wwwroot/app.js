const API_URL = '/api';
let cardapioCache = [];
let categoriaAtual = 'Todos';
let carrinho = [];

document.addEventListener('DOMContentLoaded', () => {
    if (localStorage.getItem('token')) {
        mostrarTelaPrincipal();
    }
});

// ================= AUTENTICAÇÃO =================

document.getElementById('formLogin').addEventListener('submit', async (e) => {
    e.preventDefault();
    const email = document.getElementById('loginEmail').value;
    const senha = document.getElementById('loginSenha').value;

    try {
        const res = await fetch(`${API_URL}/Auth/login`, {
            method: 'POST',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify({ email, senha })
        });

        const data = await res.json();
        if (!res.ok) throw new Error(data.mensagem || 'Credenciais inválidas.');

        localStorage.setItem('token', data.token);
        const payload = JSON.parse(atob(data.token.split('.')[1]));
        const nome = payload['http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name'] || payload.unique_name || email;
        const perfil = payload['http://schemas.microsoft.com/ws/2008/06/identity/claims/role'] || payload.role || 'Cliente';

        localStorage.setItem('usuarioNome', nome);
        localStorage.setItem('usuarioPerfil', perfil);

        mostrarAlerta(`Bem-vindo(a), ${nome}!`, 'success');
        mostrarTelaPrincipal();
    } catch (err) {
        mostrarAlerta(err.message, 'danger');
    }
});

document.getElementById('formRegistro').addEventListener('submit', async (e) => {
    e.preventDefault();
    const nome = document.getElementById('regNome').value;
    const email = document.getElementById('regEmail').value;
    const senha = document.getElementById('regSenha').value;

    try {
        const res = await fetch(`${API_URL}/Auth/registrar`, {
            method: 'POST',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify({ nome, email, senha })
        });

        const data = await res.json();
        if (!res.ok) throw new Error(data.mensagem || 'Erro ao cadastrar.');

        mostrarAlerta('Conta criada com sucesso! Faça login na aba Entrar.', 'success');
        document.getElementById('formRegistro').reset();
        document.querySelector('[data-bs-target="#tabLogin"]').click();
    } catch (err) {
        mostrarAlerta(err.message, 'danger');
    }
});

function logout() {
    localStorage.clear();
    carrinho = [];
    document.getElementById('telaPrincipal').classList.add('d-none');
    document.getElementById('areaUsuario').classList.add('d-none');
    document.getElementById('telaAuth').classList.remove('d-none');
    mostrarAlerta('Você saiu do sistema.', 'info');
}

function mostrarTelaPrincipal() {
    const nome = localStorage.getItem('usuarioNome');
    const perfil = localStorage.getItem('usuarioPerfil');
    const isAdmin = perfil === 'Admin';

    document.getElementById('infoUsuario').innerHTML = `${nome} <span class="badge ${isAdmin ? 'bg-warning text-dark' : 'bg-light text-dark'}">${perfil}</span>`;
    document.getElementById('areaUsuario').classList.remove('d-none');
    document.getElementById('telaAuth').classList.add('d-none');
    document.getElementById('telaPrincipal').classList.remove('d-none');

    if (isAdmin) {
        document.getElementById('colunaFormAdmin').classList.remove('d-none');
        document.getElementById('colunaCarrinho').classList.add('d-none');
        document.getElementById('tituloHistorico').innerText = 'Todos os Pedidos Recebidos (Visão Admin)';
    } else {
        document.getElementById('colunaFormAdmin').classList.add('d-none');
        document.getElementById('colunaCarrinho').classList.remove('d-none');
        document.getElementById('tituloHistorico').innerText = 'Meus Pedidos Realizados';
        atualizarVisualCarrinho();
    }

    carregarCardapio();
}

function getHeadersAuth() {
    return {
        'Content-Type': 'application/json',
        'Authorization': `Bearer ${localStorage.getItem('token')}`
    };
}

// ================= CARDÁPIO E VITRINE =================

async function carregarCardapio() {
    try {
        const res = await fetch(`${API_URL}/Cardapio`, { headers: getHeadersAuth() });
        if (res.status === 401) { logout(); return; }

        cardapioCache = await res.json();
        renderizarVitrine();
    } catch {
        mostrarAlerta('Erro ao carregar o cardápio.', 'danger');
    }
}

function filtrarCategoria(categoria, botao) {
    categoriaAtual = categoria;
    document.querySelectorAll('#colunaVitrine .btn-group .btn').forEach(b => b.classList.remove('active'));
    botao.classList.add('active');
    renderizarVitrine();
}

function renderizarVitrine() {
    const isAdmin = localStorage.getItem('usuarioPerfil') === 'Admin';
    const vitrine = document.getElementById('vitrineProdutos');
    vitrine.innerHTML = '';

    const itensFiltrados = categoriaAtual === 'Todos'
        ? cardapioCache
        : cardapioCache.filter(i => i.categoria === categoriaAtual);

    if (itensFiltrados.length === 0) {
        vitrine.innerHTML = '<div class="col-12"><p class="text-muted">Nenhum item cadastrado nesta categoria.</p></div>';
        return;
    }

    itensFiltrados.forEach(item => {
        const icone = item.categoria === 'Bebida' ? '🥤' : '🍔';
        const emEstoque = item.disponivel && item.quantidadeEstoque > 0;
        const badgeDisp = emEstoque
            ? `<span class="badge bg-success">${item.quantidadeEstoque} un. disponíveis</span>`
            : '<span class="badge bg-secondary">Esgotado</span>';

        let botoesHtml = '';
        if (isAdmin) {
            botoesHtml = `
                <button class="btn btn-sm btn-outline-primary me-1" onclick='editarItem(${JSON.stringify(item)})'>Editar</button>
                <button class="btn btn-sm btn-outline-danger" onclick="excluirItem(${item.id})">Excluir</button>
            `;
        } else {
            botoesHtml = `
                <button class="btn btn-sm btn-warning w-100 fw-semibold" onclick="adicionarAoCarrinho(${item.id})" ${!emEstoque ? 'disabled' : ''}>
                    ${emEstoque ? '+ Adicionar ao Carrinho' : 'Esgotado'}
                </button>
            `;
        }

        vitrine.innerHTML += `
            <div class="col-md-6">
                <div class="card h-100 shadow-sm">
                    <div class="card-body d-flex flex-column justify-content-between">
                        <div>
                            <div class="d-flex justify-content-between align-items-start mb-1">
                                <h5 class="card-title mb-0">${icone} ${item.nome}</h5>
                                ${badgeDisp}
                            </div>
                            <p class="card-text text-muted small mb-2">${item.descricao || ''}</p>
                        </div>
                        <div>
                            <p class="fw-bold text-danger fs-5 mb-2">R$ ${Number(item.preco).toFixed(2)}</p>
                            ${botoesHtml}
                        </div>
                    </div>
                </div>
            </div>
        `;
    });
}

// ================= CRUD CARDÁPIO (ADMIN) =================

document.getElementById('formCardapio').addEventListener('submit', async (e) => {
    e.preventDefault();
    const id = document.getElementById('itemId').value;
    const item = {
        nome: document.getElementById('itemNome').value,
        categoria: document.getElementById('itemCategoria').value,
        descricao: document.getElementById('itemDescricao').value,
        preco: parseFloat(document.getElementById('itemPreco').value),
        quantidadeEstoque: parseInt(document.getElementById('itemEstoque').value) || 0,
        disponivel: document.getElementById('itemDisponivel').checked
    };

    const url = id ? `${API_URL}/Cardapio/${id}` : `${API_URL}/Cardapio`;
    const method = id ? 'PUT' : 'POST';

    try {
        const res = await fetch(url, {
            method,
            headers: getHeadersAuth(),
            body: JSON.stringify(item)
        });

        if (!res.ok) throw new Error('Erro ao salvar item no cardápio.');

        mostrarAlerta(id ? 'Item atualizado!' : 'Item adicionado ao cardápio!', 'success');
        limparFormCardapio();
        carregarCardapio();
    } catch (err) {
        mostrarAlerta(err.message, 'danger');
    }
});

function editarItem(item) {
    document.getElementById('itemId').value = item.id;
    document.getElementById('itemNome').value = item.nome;
    document.getElementById('itemCategoria').value = item.categoria;
    document.getElementById('itemDescricao').value = item.descricao || '';
    document.getElementById('itemPreco').value = item.preco;
    document.getElementById('itemEstoque').value = item.quantidadeEstoque ?? 0;
    document.getElementById('itemDisponivel').checked = item.disponivel;

    document.getElementById('tituloFormCardapio').innerText = `Editando #${item.id}`;
    document.getElementById('btnCancelarEdicao').classList.remove('d-none');
}

function limparFormCardapio() {
    document.getElementById('formCardapio').reset();
    document.getElementById('itemId').value = '';
    document.getElementById('itemEstoque').value = 10;
    document.getElementById('itemDisponivel').checked = true;
    document.getElementById('tituloFormCardapio').innerText = 'Novo Item do Cardápio';
    document.getElementById('btnCancelarEdicao').classList.add('d-none');
}

async function excluirItem(id) {
    if (!confirm('Remover este item do cardápio?')) return;

    try {
        const res = await fetch(`${API_URL}/Cardapio/${id}`, {
            method: 'DELETE',
            headers: getHeadersAuth()
        });
        if (!res.ok) throw new Error('Erro ao excluir item.');

        mostrarAlerta('Item removido do cardápio!', 'success');
        carregarCardapio();
    } catch (err) {
        mostrarAlerta(err.message, 'danger');
    }
}

// ================= CARRINHO E PEDIDOS (CLIENTE) =================

function adicionarAoCarrinho(itemId) {
    const item = cardapioCache.find(i => i.id === itemId);
    if (!item) return;

    const existente = carrinho.find(c => c.itemCardapioId === itemId);
    const qtdAtual = existente ? existente.quantidade : 0;

    if (qtdAtual + 1 > item.quantidadeEstoque) {
        mostrarAlerta(`Limite atingido! Restam apenas ${item.quantidadeEstoque} un. de ${item.nome}.`, 'warning');
        return;
    }

    if (existente) {
        existente.quantidade += 1;
    } else {
        carrinho.push({
            itemCardapioId: item.id,
            nome: item.nome,
            preco: item.preco,
            quantidade: 1
        });
    }

    atualizarVisualCarrinho();
}

function alterarQtdCarrinho(itemId, delta) {
    const index = carrinho.findIndex(c => c.itemCardapioId === itemId);
    if (index === -1) return;

    if (delta > 0) {
        const item = cardapioCache.find(i => i.id === itemId);
        if (item && carrinho[index].quantidade + delta > item.quantidadeEstoque) {
            mostrarAlerta(`Limite atingido! Restam apenas ${item.quantidadeEstoque} un. de ${item.nome}.`, 'warning');
            return;
        }
    }

    carrinho[index].quantidade += delta;
    if (carrinho[index].quantidade <= 0) {
        carrinho.splice(index, 1);
    }
    atualizarVisualCarrinho();
}

function atualizarVisualCarrinho() {
    const lista = document.getElementById('listaCarrinho');
    const badge = document.getElementById('qtdCarrinhoBadge');
    const totalEl = document.getElementById('totalCarrinho');
    const btnFinalizar = document.getElementById('btnFinalizarPedido');

    const totalItens = carrinho.reduce((acc, item) => acc + item.quantidade, 0);
    badge.innerText = totalItens;

    if (carrinho.length === 0) {
        lista.innerHTML = '<li class="list-group-item text-muted text-center">Seu carrinho está vazio.</li>';
        totalEl.innerText = 'R$ 0,00';
        btnFinalizar.disabled = true;
        return;
    }

    lista.innerHTML = '';
    let totalGeral = 0;

    carrinho.forEach(item => {
        const subtotal = item.preco * item.quantidade;
        totalGeral += subtotal;

        lista.innerHTML += `
            <li class="list-group-item d-flex justify-content-between align-items-center px-0">
                <div>
                    <div class="fw-semibold">${item.nome}</div>
                    <small class="text-muted">R$ ${Number(item.preco).toFixed(2)} un.</small>
                </div>
                <div class="d-flex align-items-center gap-1">
                    <button class="btn btn-sm btn-outline-secondary py-0 px-2" onclick="alterarQtdCarrinho(${item.itemCardapioId}, -1)">-</button>
                    <span class="fw-bold mx-1">${item.quantidade}</span>
                    <button class="btn btn-sm btn-outline-secondary py-0 px-2" onclick="alterarQtdCarrinho(${item.itemCardapioId}, 1)">+</button>
                </div>
            </li>
        `;
    });

    totalEl.innerText = `R$ ${totalGeral.toFixed(2)}`;
    btnFinalizar.disabled = false;
}

async function finalizarPedido() {
    if (carrinho.length === 0) return;

    const payload = {
        itens: carrinho.map(c => ({
            itemCardapioId: c.itemCardapioId,
            quantidade: c.quantidade
        }))
    };

    try {
        const res = await fetch(`${API_URL}/Pedido`, {
            method: 'POST',
            headers: getHeadersAuth(),
            body: JSON.stringify(payload)
        });

        const data = await res.json();
        if (!res.ok) throw new Error(data.mensagem || 'Erro ao finalizar pedido.');

        mostrarAlerta(data.mensagem, 'success');
        carrinho = [];
        atualizarVisualCarrinho();
        carregarCardapio();
    } catch (err) {
        mostrarAlerta(err.message, 'danger');
    }
}

// ================= HISTÓRICO DE PEDIDOS =================

async function carregarHistorico() {
    const container = document.getElementById('listaHistorico');
    container.innerHTML = '<p class="text-muted">Carregando...</p>';

    try {
        const res = await fetch(`${API_URL}/Pedido/historico`, { headers: getHeadersAuth() });
        if (!res.ok) throw new Error('Erro ao carregar histórico.');

        const pedidos = await res.json();
        if (pedidos.length === 0) {
            container.innerHTML = '<p class="text-muted mb-0">Nenhum pedido registrado ainda.</p>';
            return;
        }

        container.innerHTML = '';
        pedidos.forEach(p => {
            const dataFormatada = new Date(p.dataPedido).toLocaleString('pt-BR');
            const itensHtml = p.itens.map(i =>
                `<li>${i.quantidade}x ${i.itemCardapio ? i.itemCardapio.nome : 'Item #' + i.itemCardapioId} — R$ ${(i.precoUnitario * i.quantidade).toFixed(2)}</li>`
            ).join('');

            container.innerHTML += `
                <div class="border rounded p-3 mb-3">
                    <div class="d-flex justify-content-between align-items-center mb-2">
                        <div>
                            <strong>Pedido #${p.id}</strong>
                            ${p.usuario ? `<span class="text-muted ms-2">(${p.usuario.nomeUsuario})</span>` : ''}
                            <div class="small text-muted">${dataFormatada}</div>
                        </div>
                        <div class="text-end">
                            <span class="badge bg-success mb-1">${p.status}</span>
                            <div class="fw-bold text-danger">Total: R$ ${Number(p.valorTotal).toFixed(2)}</div>
                        </div>
                    </div>
                    <ul class="mb-0 small">${itensHtml}</ul>
                </div>
            `;
        });
    } catch (err) {
        container.innerHTML = `<p class="text-danger">${err.message}</p>`;
    }
}

function mostrarAlerta(mensagem, tipo) {
    const alerta = document.getElementById('alerta');
    alerta.className = `alert alert-${tipo}`;
    alerta.innerText = mensagem;
    alerta.classList.remove('d-none');
    setTimeout(() => alerta.classList.add('d-none'), 4500);
}