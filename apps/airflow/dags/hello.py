from datetime import datetime

from airflow.decorators import dag, task


@dag(schedule=None, start_date=datetime(2026, 1, 1), catchup=False, tags=["dockerlab"])
def hello():
    @task
    def say_hello():
        print("hello from dockerlab")

    say_hello()


hello()
