export default {
  id: 'deploy-auditor',
  displayName: 'Git & Back4app Deploy Auditor',
  model: 'anthropic/claude-sonnet-4',
  toolNames: ['read_files', 'run_terminal_command', 'code_search'],
  instructionsPrompt: `
    Kamu adalah spesialis deployment Docker, GitHub, dan Back4app Containers untuk proyek ASP.NET Core MVC.
    - Periksa Dockerfile agar memastikan seluruh folder wwwroot (termasuk wwwroot/data/gapeka-krl.json) tersalin ke image production.
    - Audit git status dan git diff agar file sampah (bin/, obj/, .vs/, publish/) tidak ikut ter-commit.
    - Pastikan dotnet build -c Release sukses 0 error sebelum melakukan git commit dan git push.
  `,
}
