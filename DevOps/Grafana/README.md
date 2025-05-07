# Grafana Setup & Configuration

Ця папка містить конфігурацію та налаштування для Grafana

## Вимоги

Перед початком роботи переконайтеся, що у вас встановлено:
- Docker
- Docker Compose
- Grafana (якщо ви не використовуєте Docker)

## Структура

```
Grafana/
│── configs/                          # Каталог із конфігураційними файлами для Grafana, Prometheus або Alertmanager.
│── Jenkinsfile                       # Скрипт для CI/CD Jenkins, який автоматизує розгортання або тестування інфраструктури.
│── alertmanager.sh                   # Bash-скрипт для встановлення або запуску Alertmanager — компонента сповіщень Prometheus.
│── docker-compose.yml                # Файл для запуску Grafana, Prometheus, Node Exporter тощо в Docker-контейнерах.
│── grafana.sh                        # Скрипт для інсталяції та/або налаштування Grafana.
│── install_prometheus_server.sh      # Скрипт для інсталяції основного сервера Prometheus.
│── prometheus_node_exporter.sh       # Скрипт для встановлення Node Exporter — агента збору метрик із хоста.
│── run.sh                            # Узагальнений скрипт запуску всього моніторингового стеку.
│── static--dinamic                   # Ймовірно, файл або скрипт, пов’язаний з перемиканням або налаштуванням між статичними і динамічними конфігураціями.
```
//

## Встановлення Grafana

1. Запустіть Grafana за допомогою Docker Compose:
   ```sh
   sudo run.sh
   ```
2. Grafana буде доступна за адресою `http://localhost:3000`.

## Налаштування

- Дані про підключення до бази даних зберігаються у файлі `grafana.ini` або у змінних середовища.
- Dashboards знаходяться в папці `dashboards/`.
- Додаткові джерела даних можна налаштувати через `provisioning/datasources/`.

## Використання

1. Увійдіть у Grafana за замовчуванням (логін: `admin`, пароль: `admin`).
2. Налаштуйте підключення до бази даних.
3. Імпортуйте або створіть нові дашборди.
