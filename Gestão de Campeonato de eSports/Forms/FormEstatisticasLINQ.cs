
using Gestão_de_Campeonato_de_eSports.Modelo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace Gestão_de_Campeonato_de_eSports.Forms
{
    public partial class FormEstatisticasLINQ : Form
    {
        private bool _carregando = false;

        public FormEstatisticasLINQ()
        {
            InitializeComponent();

            // Garantir que todos os eventos estão ligados.
            Load -= FormEstatisticasLINQ_Load;
            Load += FormEstatisticasLINQ_Load;

            cmbFiltroTorneio.SelectedIndexChanged -= cmbFiltroTorneio_SelectedIndexChanged;
            cmbFiltroTorneio.SelectedIndexChanged += cmbFiltroTorneio_SelectedIndexChanged;

            btnPesquisar.Click -= btnPesquisar_Click;
            btnPesquisar.Click += btnPesquisar_Click;

            txtPesquisarNick.TextChanged -= txtPesquisarNick_TextChanged;
            txtPesquisarNick.TextChanged += txtPesquisarNick_TextChanged;
        }

        private void FormEstatisticasLINQ_Load(object sender, EventArgs e)
        {
            try
            {
                _carregando = true;

                DadosGlobais.CarregarTudo();

                CarregarComboTorneios();

                _carregando = false;

                CarregarEstatisticasTorneio();
                AtualizarPesquisaNickname();
            }
            catch (Exception ex)
            {
                _carregando = false;
                GestorLogs.RegistarErro(ex, Name);

                MessageBox.Show(
                    "Erro ao carregar estatísticas: " + ex.Message,
                    "Erro",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private List<TorneioMock> ObterTorneios()
        {
            return DadosGlobais.Torneios ?? new List<TorneioMock>();
        }

        private List<Jogares> ObterJogadores()
        {
            return DadosGlobais.Jogadores ?? new List<Jogares>();
        }

        private void CarregarComboTorneios()
        {
            var opcoes = new List<TorneioMock>
            {
                new TorneioMock
                {
                    Id = 0,
                    Nome = "Todos os Torneios"
                }
            };

            opcoes.AddRange(ObterTorneios());

            cmbFiltroTorneio.DataSource = null;
            cmbFiltroTorneio.DisplayMember = "Nome";
            cmbFiltroTorneio.ValueMember = "Id";
            cmbFiltroTorneio.DataSource = opcoes;
            cmbFiltroTorneio.SelectedIndex = 0;
        }

        private List<TorneioMock> TorneiosSelecionados()
        {
            var selecionado = cmbFiltroTorneio.SelectedItem as TorneioMock;

            if (selecionado == null)
                return new List<TorneioMock>();

            if (selecionado.Id == 0)
                return ObterTorneios();

            return ObterTorneios()
                .Where(t => t.Id == selecionado.Id)
                .ToList();
        }

        private void cmbFiltroTorneio_SelectedIndexChanged(
            object sender, EventArgs e)
        {
            if (_carregando)
                return;

            CarregarEstatisticasTorneio();
        }

        private void CarregarEstatisticasTorneio()
        {
            var torneios = TorneiosSelecionados();

            var classificacao = torneios
                .SelectMany(t =>
                    (t.Equipas ?? new List<EquipaMock>())
                    .Select(eq =>
                    {
                        var partidas = t.Partidas ?? new List<Partidas>();

                        int vitorias = partidas.Count(p =>
                            (p.IdEquipaA == eq.Id && p.ResultadoA > p.ResultadoB) ||
                            (p.IdEquipaB == eq.Id && p.ResultadoB > p.ResultadoA));

                        int derrotas = partidas.Count(p =>
                            (p.IdEquipaA == eq.Id && p.ResultadoA < p.ResultadoB) ||
                            (p.IdEquipaB == eq.Id && p.ResultadoB < p.ResultadoA));

                        int empates = partidas.Count(p =>
                            (p.IdEquipaA == eq.Id || p.IdEquipaB == eq.Id) &&
                            p.ResultadoA == p.ResultadoB);

                        return new
                        {
                            Torneio = t.Nome,
                            Equipa = eq.Nome,
                            Jogos = vitorias + derrotas + empates,
                            Vitorias = vitorias,
                            Empates = empates,
                            Derrotas = derrotas,
                            Pontos = vitorias * 3 + empates
                        };
                    }))
                .OrderByDescending(x => x.Pontos)
                .ThenByDescending(x => x.Vitorias)
                .ToList();

            var tabela = classificacao
                .Select((x, i) => new
                {
                    Posicao = i + 1,
                    x.Equipa,
                    x.Jogos,
                    x.Vitorias,
                    x.Empates,
                    x.Derrotas,
                    x.Pontos
                })
                .ToList();

            dgvTabelaClassificativa.DataSource = null;
            dgvTabelaClassificativa.DataSource = tabela;

            var top3 = ObterJogadores()
                .Select(j => new
                {
                    Nickname = j.Nickname,
                    Equipa = "—",
                    MediaPontos = j.Pontuacoes != null &&
                                  j.Pontuacoes.Any()
                        ? j.Pontuacoes.Average()
                        : 0
                })
                .OrderByDescending(j => j.MediaPontos)
                .Take(3)
                .Select((j, i) => new
                {
                    Posicao = i + 1,
                    j.Nickname,
                    j.Equipa,
                    j.MediaPontos
                })
                .ToList();

            dgvTop3Jogadores.DataSource = null;
            dgvTop3Jogadores.DataSource = top3;
        }

        private void btnPesquisar_Click(object sender, EventArgs e)
        {
            try
            {
                string termo = (txtPesquisarNick.Text ?? "")
                    .Trim();

                var resultado = ObterJogadores()
                    .Where(j =>
                        string.IsNullOrWhiteSpace(termo) ||
                        (!string.IsNullOrEmpty(j.Nickname) &&
                         j.Nickname.IndexOf(
                             termo,
                             StringComparison.OrdinalIgnoreCase) >= 0) ||
                        (!string.IsNullOrEmpty(j.Nome) &&
                         j.Nome.IndexOf(
                             termo,
                             StringComparison.OrdinalIgnoreCase) >= 0))
                    .Select(j => new
                    {
                        j.Id,
                        j.Nome,
                        j.Nickname,
                        j.Idade,
                        Equipa = "—",
                        Media = j.Pontuacoes != null &&
                                j.Pontuacoes.Any()
                            ? j.Pontuacoes.Average()
                            : 0
                    })
                    .ToList();

                dgvResultPesquisaNickname.DataSource = null;
                dgvResultPesquisaNickname.DataSource = resultado;

                if (!string.IsNullOrWhiteSpace(termo) &&
                    resultado.Count == 0)
                {
                    MessageBox.Show(
                        "Nenhum jogador encontrado.",
                        "Pesquisa",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                GestorLogs.RegistarErro(ex, Name);

                MessageBox.Show(
                    "Erro na pesquisa: " + ex.Message,
                    "Erro",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void txtPesquisarNick_TextChanged(
            object sender, EventArgs e)
        {
            if (!_carregando)
                AtualizarPesquisaNickname();
        }

        private void AtualizarPesquisaNickname()
        {
            btnPesquisar_Click(null, EventArgs.Empty);
        }

        private void btnVoltarMenu_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {

        }
    }
}
