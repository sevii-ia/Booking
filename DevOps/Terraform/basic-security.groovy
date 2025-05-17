#!groovy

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

// Install suggested plugins
println "--> installing suggested plugins"
def pluginParameter = [
    "git",
    "workflow-aggregator",
    "blueocean",
    "credentials-binding",
    "docker-workflow"
]

def pm = instance.getPluginManager()
def uc = instance.getUpdateCenter()

pluginParameter.each { pluginName ->
    if (!pm.getPlugin(pluginName)) {
        def plugin = uc.getPlugin(pluginName)
        if (plugin) {
            println "--> installing plugin: ${pluginName}"
            plugin.deploy()
        } else {
            println "--> plugin not found in update center: ${pluginName}"
        }
    }
}

instance.save()
