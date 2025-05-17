import jenkins.model.*
import hudson.security.*
import jenkins.install.*
import java.util.logging.Logger

def log = Logger.getLogger("")
def instance = Jenkins.getInstance()

println "--> creating local user 'admin'"

def hudsonRealm = new HudsonPrivateSecurityRealm(false)
hudsonRealm.createAccount('admin','admin')
instance.setSecurityRealm(hudsonRealm)

def strategy = new FullControlOnceLoggedInAuthorizationStrategy()
instance.setAuthorizationStrategy(strategy)

// Skip setup wizard
println "--> skipping setup wizard"
InstallState.INITIAL_SETUP_COMPLETED.initializeState()

// Update Update Center data
def uc = instance.getUpdateCenter()
println "--> updating update center"
uc.updateAllSites()

// Wait until Update Center data is available
def maxAttempts = 30
def waitInterval = 5000

def pluginsToInstall = [
    "git",
    "workflow-aggregator",
    "blueocean",
    "credentials-binding",
    "docker-workflow"
]

int attempts = 0
while (uc.getPlugin("git") == null && attempts < maxAttempts) {
    println "--> waiting for update center... (${attempts + 1})"
    sleep(waitInterval)
    attempts++
}

println "--> installing suggested plugins"

pluginsToInstall.each { pluginName ->
    def plugin = uc.getPlugin(pluginName)
    if (plugin && !instance.getPluginManager().getPlugin(pluginName)) {
        println "--> installing plugin: ${pluginName}"
        plugin.deploy()
    } else if (!plugin) {
        println "--> plugin not found: ${pluginName}"
    }
}

println "--> setting Jenkins URL"
def jlc = JenkinsLocationConfiguration.get()
jlc.setUrl("http://0.0.0.0:8080/")
jlc.save()

instance.save()
