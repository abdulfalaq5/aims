import re

infile = "backup-0225-GIS.sql"
outfile = "insert_to_sqlserver.sql"

schemas = {
    'public.gis_layers': '([id], [layer_name], [geo_json], [updated_at], [group_type], [color])',
    'public.inspeksi_gallery': '([id_gallery], [id_inspeksi_point], [image_url], [description])',
    'public.inspeksi_point': '([id_point], [lat], [long_col], [name], [year], [layer_id], [segment_id], [category], [identity])'
}

statements = []
current_stmt = []
in_statement = False

with open(infile, 'r') as f:
    for line in f:
        # Check if the line is the start of an INSERT statement
        if line.startswith("INSERT INTO "):
            if in_statement:
                # If we were already in a statement, save it before starting a new one
                statements.append("".join(current_stmt))
            in_statement = True
            current_stmt = [line]
            
            # It's possible the statement is just one line
            if line.strip().endswith(");"):
                statements.append("".join(current_stmt))
                current_stmt = []
                in_statement = False
        elif in_statement:
            current_stmt.append(line)
            # If the current line is the end of the statement
            # A typical dump ends the insert with ');'
            if line.strip().endswith(");"):
                statements.append("".join(current_stmt))
                current_stmt = []
                in_statement = False

if in_statement and current_stmt:
    statements.append("".join(current_stmt))

with open(outfile, 'w') as out:
    out.write("USE [aims];\nGO\n\n")
    
    current_table = None
    
    for stmt in statements:
        # Strip trailing newlines and semicolon
        stmt_clean = stmt.strip()
        if stmt_clean.endswith(";"):
            stmt_clean = stmt_clean[:-1]
            
        parts = stmt_clean.split(" VALUES ", 1)
        if len(parts) == 2:
            table_name = parts[0].replace("INSERT INTO ", "").strip()
            values = parts[1].strip()
            
            if table_name == 'public.gis_layers':
                if values.startswith("(") and values.endswith(")"):
                    inner_values = values[1:-1]
                    m = re.match(r"^(.*),\s*('[^']*'|NULL|null)\s*,\s*('[^']*'|NULL|null)\s*,\s*('[^']*'|NULL|null)\s*,\s*('[^']*'|NULL|null)\s*,\s*('[^']*'|NULL|null)$", inner_values, re.IGNORECASE | re.DOTALL)
                    if m:
                        pre_json_id_layer = m.group(1)
                        val_created_at = m.group(2)
                        val_updated_at = m.group(3)
                        val_group_type = m.group(4)
                        val_geo_type = m.group(5)
                        val_color = m.group(6)
                        
                        values = f"({pre_json_id_layer}, {val_updated_at}, {val_group_type}, {val_color})"
                    else:
                        print("Warning: regex didn't match for line:", stmt[:100])
            
            if table_name != current_table:
                if current_table:
                    out.write(f"SET IDENTITY_INSERT [dbo].[{current_table.split('.')[1]}] OFF;\nGO\n\n")
                current_table = table_name
                out.write(f"SET IDENTITY_INSERT [dbo].[{table_name.split('.')[1]}] ON;\nGO\n\n")
            
            columns = schemas.get(table_name, "")
            table_clean = table_name.split('.')[1]
            out.write(f"INSERT INTO [dbo].[{table_clean}] {columns} VALUES {values};\n")
            
    if current_table:
        out.write(f"SET IDENTITY_INSERT [dbo].[{current_table.split('.')[1]}] OFF;\nGO\n\n")

print(f"Conversion complete. Check {outfile}")
