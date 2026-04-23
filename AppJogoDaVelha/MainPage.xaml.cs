using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using Accessibility;

namespace AppJogodaVelha
{
	public partial class MainPage : ContentPage
	{
		string vez = "X";

		public MainPage()
		{
			InitializeComponent();
		}

		private async void Button_Clicked(object sender, EventArgs e)
		{
			Button btn = (Button)sender;

			btn.IsEnabled = false;

			if (vez == "X")
			{
				btn.Text = "❤️";
				btn.TextColor = Colors.Red;
			}
			else
			{
				btn.Text = "🌸";
				btn.TextColor = Colors.DeepPink;
			}

			if (VerificarVitoria(vez))
			{
				await DisplayAlert("Fim de Jogo", $"{btn.Text} ganhou!", "OK");
				Zerar();
				return;
			}

			if (VerificarEmpate())
			{
				await DisplayAlert("Fim de Jogo", "Empate!", "OK");
				Zerar();
				return;
			}

			vez = (vez == "X") ? "O" : "X";

			// IA joga
			if (vez == "O")
			{
				JogadaIA();
			}
		}

		bool VerificarVitoria(string jogador)
		{
			string simbolo = jogador == "X" ? "❤️" : "🌸";

			return
				(btn10.Text == simbolo && btn11.Text == simbolo && btn12.Text == simbolo) ||
				(btn20.Text == simbolo && btn21.Text == simbolo && btn22.Text == simbolo) ||
				(btn30.Text == simbolo && btn31.Text == simbolo && btn32.Text == simbolo) ||

				(btn10.Text == simbolo && btn20.Text == simbolo && btn30.Text == simbolo) ||
				(btn11.Text == simbolo && btn21.Text == simbolo && btn31.Text == simbolo) ||
				(btn12.Text == simbolo && btn22.Text == simbolo && btn32.Text == simbolo) ||

				(btn10.Text == simbolo && btn21.Text == simbolo && btn32.Text == simbolo) ||
				(btn12.Text == simbolo && btn21.Text == simbolo && btn30.Text == simbolo);
		}

		bool VerificarEmpate()
		{
			return !btn10.IsEnabled && !btn11.IsEnabled && !btn12.IsEnabled &&
				   !btn20.IsEnabled && !btn21.IsEnabled && !btn22.IsEnabled &&
				   !btn30.IsEnabled && !btn31.IsEnabled && !btn32.IsEnabled;
		}

		void JogadaIA()
		{
			var botoes = new List<Button> { btn10, btn11, btn12, btn20, btn21, btn22, btn30, btn31, btn32 };

			var livres = botoes.Where(b => b.IsEnabled).ToList();

			if (livres.Count == 0) return;

			var random = new Random();
			var escolha = livres[random.Next(livres.Count)];

			escolha.Text = "🌸";
			escolha.TextColor = Colors.DeepSkyBlue;
			escolha.IsEnabled = false;

			if (VerificarVitoria("O"))
			{
				MainThread.BeginInvokeOnMainThread(async () =>
				{
					await DisplayAlert("Fim de Jogo", "🌸 ganhou!", "OK");
					Zerar();
				});
				return;
			}

			if (VerificarEmpate())
			{
				MainThread.BeginInvokeOnMainThread(async () =>
				{
					await DisplayAlert("Fim de Jogo", "Empate!", "OK");
					Zerar();
				});
				return;
			}

			vez = "X";
		}

		void Zerar()
		{
			var botoes = new List<Button> { btn10, btn11, btn12, btn20, btn21, btn22, btn30, btn31, btn32 };

			foreach (var btn in botoes)
			{
				btn.Text = "";
				btn.IsEnabled = true;
			}

			vez = "X";
		}
	}
}



