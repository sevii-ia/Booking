import jenkins.model.*
import hudson.security.*
import jenkins.install.*
import java.util.logging.Logger
import hudson.util.*
import jenkins.*
import hudson.security.csrf.DefaultCrumbIssuer
import org.jenkinsci.plugins.workflow.job.*
import org.jenkinsci.plugins.workflow.cps.*
import hudson.plugins.git.*
import java.nio.file.Files
import java.nio.file.Paths

def log = Logger.getLogger("")
def instance = Jenkins.get()

// Перевірка, чи Jenkins вже налаштовано
if (!InstallState.INITIAL_SETUP_COMPLETED.isSetupComplete()) {

    println "--> Jenkins ще не налаштовано, виконуємо автоматичне налаштування"

    println "--> Creating local user 'admin'"

    // Створення локального користувача
    def hudsonRealm = new HudsonPrivateSecurityRealm(false)
    hudsonRealm.createAccount('admin', 'admin')
    instance.setSecurityRealm(hudsonRealm)

    def strategy = new FullControlOnceLoggedInAuthorizationStrategy()
    instance.setAuthorizationStrategy(strategy)

    // Увімкнення CSRF захисту (опціонально)
    instance.setCrumbIssuer(new DefaultCrumbIssuer(true))

    instance.save()

    // Видалення файлу initialAdminPassword (якщо існує)
    def initialAdminPasswordPath = Paths.get("/var/lib/jenkins/secrets/initialAdminPassword")
    if (Files.exists(initialAdminPasswordPath)) {
        try {
            Files.delete(initialAdminPasswordPath)
            println "--> Видалено файл initialAdminPassword"
        } catch (Exception e) {
            println "--> Не вдалося видалити файл initialAdminPassword: ${e.message}"
        }
    }

    // Пропуск майстра налаштування
    println "--> Skipping setup wizard"
    InstallState.INITIAL_SETUP_COMPLETED.initializeState()

    // Оновлення Update Center
    def uc = instance.getUpdateCenter()
    println "--> Updating update center"
    uc.updateAllSites()

    // Очікування завершення завантаження даних Update Center
    def maxAttempts = 30
    def waitInterval = 5000
    int attempts = 0

    while (uc.getPlugin("git") == null && attempts < maxAttempts) {
        println "--> Waiting for update center... (${attempts + 1})"
        sleep(waitInterval)
        attempts++
    }

    // Очікування завершення всіх jobs у Update Center
    while (uc.getJobs().any { !it.isDone() }) {
        println "--> Waiting for plugin update jobs to finish..."
        sleep(3000)
    }

    def pluginsToInstall = [
        "git",
        "workflow-aggregator",
        "blueocean",
        "credentials-binding",
        "docker-workflow"
    ]

    println "--> Installing suggested plugins"

    pluginsToInstall.each { pluginName ->
        try {
            def plugin = uc.getPlugin(pluginName)
            if (plugin && !instance.getPluginManager().getPlugin(pluginName)) {
                println "--> Installing plugin: ${pluginName}"
                plugin.deploy()nan
            } else if (!plugin) {
                println "--> Plugin not found: ${pluginName}"
            } else {
                println "--> Plugin already installed: ${pluginName}"
            }
        } catch (Exception e) {
            println "--> Failed to install plugin ${pluginName}: ${e.message}"
        }
    }

    // Встановлення Jenkins URL
    println "--> Setting Jenkins URL"
    def jlc = JenkinsLocationConfiguration.get()
    jlc.setUrl("http://0.0.0.0:8080/")
    jlc.save()

    // Додавання Pipeline job
    println "--> Creating pipeline job 'MyPipeline'"
    def job = new WorkflowJob(instance, "MyPipeline")
    def definition = new CpsScmFlowDefinition(
      new GitSCM("https://github.com/youruser/your-repo.git"),
      "Jenkinsfile"
    )
    job.definition = definition
    instance.add(job)
    job.save()

    instance.save()

    println "--> Jenkins setup script completed."

} else {
    println "--> Jenkins вже налаштовано, пропускаємо налаштування."
}
