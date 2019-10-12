<?php

use Illuminate\Database\Seeder;
use App\User;
use App\Role;

class UsersTableSeeder extends Seeder
{
    /**
     * Run the database seeds.
     *
     * @return void
     */
    public function run()
    {
        //
        $role_admin = Role::where('name', 'admin')->first();
        $role_editor  = Role::where('name', 'editor')->first();

        $admin = new User();
        $admin->name = 'Admin';
        $admin->email = 'admin@prizbo.com';
        $admin->password = bcrypt('admin');
        $admin->phone = '03334422659';
        $admin->save();
        $admin->roles()->attach($role_admin);
        
        $editor = new User();
        $editor->name = 'Editor';
        $editor->email = 'editor@prizbo.com';
        $editor->password = bcrypt('editor');
        $editor->phone = '03334422659';
        $editor->save();
        $editor->roles()->attach($role_editor);
    }
}
