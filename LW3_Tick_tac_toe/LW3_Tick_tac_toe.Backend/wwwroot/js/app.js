(() => {
    'use strict';

    const API = '/api';

    const els = {
        board: document.getElementById('board'),
        status: document.getElementById('status'),
        statusText: document.getElementById('statusText'),
        message: document.getElementById('message'),
        scoreX: document.getElementById('scoreX'),
        scoreO: document.getElementById('scoreO'),
        scoreDraws: document.getElementById('scoreDraws'),
        cardX: document.getElementById('cardX'),
        cardO: document.getElementById('cardO'),
        newGame: document.getElementById('newGame'),
        resetScore: document.getElementById('resetScore')
    };

    const state = {
        game: null,
        score: null,
        busy: false
    };

    async function request(path, options = {}) {
        const response = await fetch(`${API}${path}`, {
            headers: { 'Content-Type': 'application/json' },
            ...options
        });

        if (response.status === 204) {
            return null;
        }

        const data = await response.json().catch(() => null);

        if (!response.ok) {
            const error = new Error(data?.error ?? `HTTP ${response.status}`);
            error.code = data?.error ?? null;
            throw error;
        }

        return data;
    }

    const api = {
        createGame: () => request('/games', { method: 'POST' }),
        move: (id, index) => request(`/games/${id}/moves`, {
            method: 'POST',
            body: JSON.stringify({ index })
        }),
        score: () => request('/score'),
        resetScore: () => request('/score/reset', { method: 'POST' })
    };

    function buildBoard() {
        const fragment = document.createDocumentFragment();

        for (let index = 0; index < 9; index++) {
            const cell = document.createElement('button');
            cell.type = 'button';
            cell.className = 'cell';
            cell.dataset.index = String(index);
            cell.dataset.mark = '';
            cell.setAttribute('aria-label', `Клітинка ${index + 1}`);
            cell.addEventListener('click', () => play(index));
            fragment.append(cell);
        }

        els.board.append(fragment);
    }

    function renderBoard() {
        const { game } = state;
        const cells = els.board.children;

        for (let index = 0; index < cells.length; index++) {
            const cell = cells[index];
            const mark = game.board[index] ?? '';

            if (cell.dataset.mark !== mark) {
                cell.textContent = mark;
                cell.dataset.mark = mark;

                if (mark) {
                    cell.classList.remove('pop');
                    void cell.offsetWidth;
                    cell.classList.add('pop');
                }
            }

            cell.disabled = Boolean(mark) || game.status !== 'inProgress';
            cell.classList.toggle('win', (game.winningLine ?? []).includes(index));
        }

        els.board.dataset.turn = game.currentPlayer;
    }

    function renderScore() {
        const score = state.score ?? { xWins: 0, oWins: 0, draws: 0 };
        els.scoreX.textContent = score.xWins;
        els.scoreO.textContent = score.oWins;
        els.scoreDraws.textContent = score.draws;
    }

    function renderStatus() {
        const { game } = state;
        const finished = game.status !== 'inProgress';

        els.status.dataset.turn = game.currentPlayer;
        els.status.dataset.state = game.status;
        els.cardX.classList.toggle('active', !finished && game.currentPlayer === 'X');
        els.cardO.classList.toggle('active', !finished && game.currentPlayer === 'O');

        if (game.status === 'won') {
            els.statusText.textContent = `Переміг гравець ${game.winner}`;
        } else if (game.status === 'draw') {
            els.statusText.textContent = 'Нічия — достойна партія';
        } else {
            els.statusText.textContent = `Зараз ходить: ${game.currentPlayer}`;
        }
    }

    function render() {
        if (!state.game) {
            return;
        }

        renderBoard();
        renderScore();
        renderStatus();
        els.newGame.disabled = false;
    }

    function showError(text) {
        els.message.textContent = text;
    }

    function clearError() {
        els.message.textContent = '';
    }

    async function play(index) {
        if (state.busy || !state.game) {
            return;
        }

        const { status, board } = state.game;

        if (status !== 'inProgress' || board[index]) {
            return;
        }

        state.busy = true;
        els.board.classList.add('busy');
        clearError();

        try {
            state.game = await api.move(state.game.id, index);

            if (state.game.status !== 'inProgress') {
                state.score = await api.score();
            }

            render();
        } catch (error) {
            switch (error.code) {
                case 'cell.taken':
                    showError('Ця клітинка вже зайнята.');
                    break;
                case 'game.finished':
                    showError('Гра вже завершена. Натисніть «Нова гра».');
                    break;
                case 'game.notFound':
                    showError('Гру не знайдено. Створіть нову.');
                    break;
                default:
                    showError('Не вдалося зробити хід. Перевірте з’єднання із сервером.');
            }
        } finally {
            state.busy = false;
            els.board.classList.remove('busy');
        }
    }

    async function newGame() {
        if (state.busy) {
            return;
        }

        state.busy = true;
        els.newGame.disabled = true;
        clearError();

        try {
            state.game = await api.createGame();
            state.score = await api.score();
            render();
        } catch {
            showError('Не вдалося створити нову гру. Перевірте з’єднання із сервером.');
            els.newGame.disabled = false;
        } finally {
            state.busy = false;
        }
    }

    async function resetScore() {
        if (state.busy) {
            return;
        }

        state.busy = true;
        els.resetScore.disabled = true;
        clearError();

        try {
            state.score = await api.resetScore();
            renderScore();
        } catch {
            showError('Не вдалося скинути рахунок. Перевірте з’єднання із сервером.');
        } finally {
            state.busy = false;
            els.resetScore.disabled = false;
        }
    }

    async function start() {
        buildBoard();
        els.newGame.addEventListener('click', newGame);
        els.resetScore.addEventListener('click', resetScore);
        els.newGame.disabled = true;

        try {
            const [game, score] = await Promise.all([api.createGame(), api.score()]);
            state.game = game;
            state.score = score;
            render();
        } catch {
            showError('Сервер недоступний. Запустіть backend і оновіть сторінку.');
            els.newGame.disabled = true;
        }
    }

    start();
})();
