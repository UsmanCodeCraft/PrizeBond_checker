<?php

namespace App\Providers;

use Illuminate\Support\ServiceProvider;
use Illuminate\Support\Facades\Schema;

class AppServiceProvider extends ServiceProvider
{
    /**
     * Register any application services.
     *
     * @return void
     */
    public function register()
    {
        //
    }

    /**
     * Bootstrap any application services.
     *
     * @return void
     */
    public function boot()
    {
        //
        Schema::defaultStringLength(191);
        /*if (getenv('APP_ENV') !== 'production') {
            DB::listen(function ($query) {
                dump([
                    'SQL Query' => $query->sql,
                    'Query Bindings' => $query->bindings,
                    'Query Time' => $query->time
                ]);
            });
        }*/
    }
}
