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
│── configs/                          # Конфігурації
│── Jenkinsfile                       # Jenkins-скрипт
│── alertmanager.sh                   # Установка Alertmanager
│── docker-compose.yml                # Docker-композиція
│── grafana.sh                        # Установка Grafana
│── install_prometheus_server.sh      # Установка Prometheus
│── prometheus_node_exporter.sh       # Установка Node Exporter
│── run.sh                            # Загальний запуск
│── static--dinamic                   # Статично/динамічне
```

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
