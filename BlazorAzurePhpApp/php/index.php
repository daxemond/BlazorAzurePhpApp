<?php
$date = date("Y-m-d H:i:s");

$users = [
    ["id" => 1, "name" => "John", "role" => "Admin"],
    ["id" => 2, "name" => "Mary", "role" => "Editor"],
    ["id" => 3, "name" => "David", "role" => "User"]
];
?>
<!DOCTYPE html>
<html>
<head>
    <title>PHP CGI Test</title>
    <style>
        body {
            font-family: Arial, sans-serif;
            margin: 20px;
        }

        .card {
            border: 1px solid #ccc;
            padding: 15px;
            border-radius: 5px;
        }

        table {
            border-collapse: collapse;
            width: 100%;
            margin-top: 15px;
        }

        th, td {
            border: 1px solid #ddd;
            padding: 8px;
        }

        th {
            background: #f0f0f0;
        }
    </style>
</head>
<body>

<div class="card">
    <h2>PHP CGI Test Page</h2>

    <p>
        Current Server Time:
        <strong><?php echo $date; ?></strong>
    </p>

    <table>
        <thead>
            <tr>
                <th>ID</th>
                <th>Name</th>
                <th>Role</th>
            </tr>
        </thead>
        <tbody>
        <?php foreach ($users as $user): ?>
            <tr>
                <td><?php echo $user["id"]; ?></td>
                <td><?php echo htmlspecialchars($user["name"]); ?></td>
                <td><?php echo htmlspecialchars($user["role"]); ?></td>
            </tr>
        <?php endforeach; ?>
        </tbody>
    </table>

    <div style="margin-top:20px;color:green;">
        PHP executed successfully.
    </div>
</div>

</body>
</html>