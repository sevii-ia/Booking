# Jenkins

The Jenkins pipelines automate image creation and application deployment.

## Pipelines

### Build

The build pipeline:

- checks out the source code;
- builds the Docker image;
- authenticates to the container registry through Jenkins credentials; and
- publishes the image.

### Deploy

The deployment pipeline:

- discovers the target instance addresses through AWS CLI;
- connects over SSH using a Jenkins-managed private key;
- removes the old container and image; and
- starts the new application container.

## Required Jenkins credentials

Create credentials in Jenkins and reference their IDs from the pipeline files. Do not place passwords, private keys, registry tokens, or cloud credentials in the repository.
