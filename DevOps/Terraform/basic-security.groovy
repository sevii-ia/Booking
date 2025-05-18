import jenkins.model.*
import hudson.security.*
import jenkins.install.*
import java.util.logging.Logger
import hudson.util.*
import java.util.concurrent.TimeUnit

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

println "--> updating update center"
def updateCenter = instance.getUpdateCenter()
updateCenter.updateAllSites()

// Wait until Update Center has plugin metadata
def maxAttempts = 30
def waitInterval = 5000
int attempts = 0

while (!updateCenter.getSites().every { it.isMetadataCached() } && attempts < maxAttempts) {
    println "--> waiting for update center metadata... (${attempts + 1})"
    sleep(waitInterval)
    attempts++
}

println "--> installing suggested plugins"

def pluginsToInstall = [
    "git",
    "workflow-aggregator",
    "blueocean",
    "credentials-binding",
    "docker-workflow"
]

def pluginManager = instance.getPluginManager()

pluginsToInstall.each { pluginName ->
    def plugin = updateCenter.getPlugin(pluginName)
    if (plugin && !pluginManager.getPlugin(pluginName)) {
        println "--> installing plugin: ${pluginName}"
        def installFuture = plugin.deploy(true)
        installFuture.get() // wait for installation
    } else if (!plugin) {
        println "--> plugin not found in update center: ${pluginName}"
    } else {
        println "--> plugin already installed: ${pluginName}"
    }
}

println "--> setting Jenkins URL"
def jlc = JenkinsLocationConfiguration.get()
jlc.setUrl("http://0.0.0.0:8080/")
jlc.save()

instance.save()
