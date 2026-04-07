using HtmlAgilityPack;
using HuntDev.Domain.Entities;
using HuntDev.Application.Repositories;

namespace HuntDev.Worker;

public class Worker : BackgroundService
{
	private readonly ILogger<Worker> _logger;
	private readonly HttpClient _httpClient;
	private readonly IJobRepository _jobRepository;

	public Worker(ILogger<Worker> logger, IJobRepository jobRepository)
	{
		_logger = logger;
		_jobRepository = jobRepository;
		_httpClient = new HttpClient();
		_httpClient.DefaultRequestHeaders.Add("User-Agent", "Mozilla/5.0 (Windows NT 10.0; Win64; x64)");
	}

	protected override async Task ExecuteAsync(CancellationToken stoppingToken)
	{
		_logger.LogInformation("HuntDev Scraper iniciado em: {time}", DateTimeOffset.Now);

		while (!stoppingToken.IsCancellationRequested)
		{
			_logger.LogInformation("Buscando novas vagas...");

			await ScrapeVagasCom(stoppingToken);

			_logger.LogInformation("Aguardando 1 hora para a próxima busca...");
			await Task.Delay(TimeSpan.FromHours(1), stoppingToken);
		}
	}

	private async Task ScrapeVagasCom(CancellationToken stoppingToken)
	{
		try
		{
			var baseUrl = "https://programathor.com.br";
			var url = $"{baseUrl}/jobs";

			_logger.LogInformation("Acessando: {Url}", url);
			var html = await _httpClient.GetStringAsync(url, stoppingToken);

			var doc = new HtmlDocument();
			doc.LoadHtml(html);

			var jobNodes = doc.DocumentNode.SelectNodes("//div[contains(@class, 'cell-list')]");

			if (jobNodes == null)
			{
				_logger.LogWarning("Nenhuma vaga encontrada. O HTML do site pode ter mudado.");
				return;
			}

			int count = 0;

			foreach (var node in jobNodes)
			{
				var titleNode = node.SelectSingleNode(".//h3");
				var title = titleNode?.InnerText.Trim() ?? "Sem Título";

				var linkNode = node.SelectSingleNode(".//a");
				var href = linkNode?.GetAttributeValue("href", "");
				var fullUrl = string.IsNullOrEmpty(href) ? "" : $"{baseUrl}{href}";

				var infoLines = node.SelectNodes(".//span")?.Select(n => n.InnerText.Trim()).ToList();
				var company = infoLines != null && infoLines.Count > 0 ? infoLines[0] : "Empresa não informada";

				var job = new Job
				{
					Title = title,
					Company = company,
					Url = fullUrl
				};

				if (!string.IsNullOrEmpty(job.Url))
				{
					bool jaExiste = await _jobRepository.ExistsByUrlAsync(job.Url);
					if (jaExiste)
					{
						_logger.LogInformation("Vaga já existe no banco, pulando: {Title}", job.Title);
						continue;
					}

					_logger.LogInformation("Entrando na vaga: {Title}...", job.Title);
					job.Description = await ExtrairDescricaoDaVaga(job.Url, stoppingToken);

					await _jobRepository.AddAsync(job);

					_logger.LogInformation("Vaga SALVA NO BANCO! Empresa: {Company}", job.Company);

					await Task.Delay(2000, stoppingToken);
				}

				count++;
			}

			_logger.LogInformation("Varredura concluída! {Count} vagas encontradas no ProgramaThor.", count);
		}
		catch (Exception ex)
		{
			_logger.LogError(ex, "Erro ao buscar vagas no ProgramaThor");
		}
	}

	private async Task<string> ExtrairDescricaoDaVaga(string url, CancellationToken stoppingToken)
	{
		try
		{
			var html = await _httpClient.GetStringAsync(url, stoppingToken);
			var doc = new HtmlDocument();
			doc.LoadHtml(html);

			var descriptionNode = doc.DocumentNode.SelectSingleNode("//div[contains(@class, 'line-height-2-4')]");

			if (descriptionNode != null)
			{
				var textoLimpo = System.Text.RegularExpressions.Regex.Replace(descriptionNode.InnerText, @"\s+", " ").Trim();
				return textoLimpo;
			}

			return "Descrição não encontrada.";
		}
		catch (Exception ex)
		{
			_logger.LogWarning("Não foi possível extrair a descrição da vaga {Url}. Erro: {Erro}", url, ex.Message);
			return string.Empty;
		}
	}
}